
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Public Module CarouselManager

    Private ReadOnly CarouselImages As New List(Of Image)()
    Private CarouselIndex As Integer = 0

    Private CarouselTimer As System.Windows.Forms.Timer
    Private CarouselPicture As PictureBox

    Private Const CarouselInterval As Integer = 4000

    ' ============================================================
    ' INITIALIZE CAROUSEL
    ' ============================================================
    Public Sub InitCarousel(host As Control)

        CarouselPicture = TryCast(
            FindByTag(host, "Carousel"),
            PictureBox
        )

        If CarouselPicture Is Nothing Then
            AppLog.Write("Carousel: PictureBox tagged Carousel not found")
            Return
        End If

        StopCarousel()
        ClearCarouselImages()

        CarouselPicture.SizeMode = PictureBoxSizeMode.Zoom

        ' Search the output folder and its parent folders
        Dim listPath As String = Nothing
        Dim folder As String = Application.StartupPath

        For i As Integer = 0 To 5

            Dim candidate As String =
        Path.Combine(folder, "CarouselImages.txt")

            If File.Exists(candidate) Then
                listPath = candidate
                Exit For
            End If

            Dim parent As DirectoryInfo =
        Directory.GetParent(folder)

            If parent Is Nothing Then Exit For

            folder = parent.FullName

        Next

        If listPath Is Nothing Then
            AppLog.Write("Carousel: CarouselImages.txt not found")
            Return
        End If

        AppLog.Write("Carousel: Using image list " & listPath)

        If Not File.Exists(listPath) Then
            AppLog.Write("Carousel: Image list not found: " & listPath)
            Return
        End If

        For Each line As String In File.ReadAllLines(listPath)

            Dim imagePath As String = line.Trim()

            If imagePath = "" OrElse imagePath.StartsWith("#") Then
                Continue For
            End If


            If Not Path.IsPathRooted(imagePath) Then

                ' Resolve images relative to CarouselImages.txt
                imagePath = Path.Combine(
        Path.GetDirectoryName(listPath),
        imagePath
    )

            End If

            Try
                If File.Exists(imagePath) Then

                    ' Copy image into memory to avoid locking files
                    Using original As Image = Image.FromFile(imagePath)
                        CarouselImages.Add(New Bitmap(original))
                    End Using

                Else
                    AppLog.Write(
                        "Carousel: Missing image " & imagePath
                    )
                End If

            Catch ex As Exception
                AppLog.Write(
                    "Carousel: Failed to load " &
                    imagePath & " - " & ex.Message
                )
            End Try

        Next

        If CarouselImages.Count = 0 Then
            AppLog.Write("Carousel: No valid images loaded")
            Return
        End If

        CarouselIndex = 0
        CarouselPicture.Image = CarouselImages(0)

        CarouselTimer = New System.Windows.Forms.Timer()
        CarouselTimer.Interval = CarouselInterval

        AddHandler CarouselTimer.Tick, AddressOf NextCarouselImage

        If CarouselImages.Count > 1 Then
            CarouselTimer.Start()
        End If

        AppLog.Write(
            $"Carousel: Loaded {CarouselImages.Count} images"
        )

    End Sub

    ' ============================================================
    ' NEXT IMAGE
    ' ============================================================
    Private Sub NextCarouselImage(
        sender As Object,
        e As EventArgs
    )

        If CarouselPicture Is Nothing OrElse
           CarouselPicture.IsDisposed OrElse
           CarouselImages.Count = 0 Then

            StopCarousel()
            Return

        End If

        CarouselIndex =
            (CarouselIndex + 1) Mod CarouselImages.Count

        CarouselPicture.Image = CarouselImages(CarouselIndex)

    End Sub

    ' ============================================================
    ' STOP CAROUSEL
    ' ============================================================
    Public Sub StopCarousel()

        If CarouselTimer IsNot Nothing Then
            CarouselTimer.Stop()
            RemoveHandler CarouselTimer.Tick,
                AddressOf NextCarouselImage
            CarouselTimer.Dispose()
            CarouselTimer = Nothing
        End If

    End Sub

    ' ============================================================
    ' CLEAN UP IMAGES
    ' ============================================================
    Private Sub ClearCarouselImages()

        If CarouselPicture IsNot Nothing AndAlso
           Not CarouselPicture.IsDisposed Then
            CarouselPicture.Image = Nothing
        End If

        For Each img As Image In CarouselImages
            img.Dispose()
        Next

        CarouselImages.Clear()
        CarouselIndex = 0

    End Sub

    Public Sub DisposeCarousel()
        StopCarousel()
        ClearCarouselImages()
        CarouselPicture = Nothing
    End Sub

End Module
