Public Class Form1
    Private gizli_kelime As String
    Private deneme_sayisi As Integer
    Private oyun_bitti As Boolean
    Private rastgele As New Random
    Private kalan_sure As Integer
    Private kelimeler1(), kelimeler2(), kelimeler3() As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        kelimeler1 = {"KALEM", "KİTAP", "ARABA", "ELMAS", "DENİZ", "BULUT", "KAPAK", "KÖPEK", "ASLAN",
                     "BALIK", "ŞEKER", "LİMON", "ÇORBA", "ORMAN", "SINIF", "ÇANTA", "KULAK", "BURUN",
                     "METAL", "DEMİR", "ALTIN", "SOKAK", "MUTLU", "TATLI", "HAMUR"}

        kelimeler2 = {"BAHÇE", "ÇİÇEK", "GÜNEŞ", "KARGA", "NEHİR", "KUZEY", "GÜNEY", "KAĞIT", "SİLGİ",
                     "KAZAK", "ÇORAP", "DUDAK", "BAKIR", "ÇELİK", "GÜMÜŞ", "KÖPRÜ", "ŞEHİR", "HIZLI",
                     "YAVAŞ", "TÜNEL", "PERDE", "ÇAKIL", "KUMAŞ", "ÇEKİÇ", "HAVUZ"}

        kelimeler3 = {"ÖĞLEN", "DÜĞÜM", "YOĞUN", "SAĞIR", "BOĞAZ", "KÖFTE", "JETON", "ZEBRA", "PÜRÜZ",
                     "LEVHA", "ÇÜRÜK", "BÜYÜK", "TÜTÜN", "FIRÇA", "VAPUR", "ÇEYİZ", "MAZOT", "YÜZÜK",
                     "ÇAMUR", "ZEHİR", "ŞAHİN", "KÜREK", "DÖVİZ", "VEZİR", "FİDAN"}

        cmb_zorluk.SelectedIndex = 1
        yeni_oyun()
    End Sub
    Private Sub yeni_oyun()
        Select Case cmb_zorluk.SelectedIndex
            Case 0
                gizli_kelime = kelimeler1(rastgele.Next(kelimeler1.Length))
            Case 1
                gizli_kelime = kelimeler2(rastgele.Next(kelimeler2.Length))
            Case 2
                gizli_kelime = kelimeler3(rastgele.Next(kelimeler3.Length))

        End Select
        deneme_sayisi = 0
        oyun_bitti = False
        txt_tahmin.Text = ""
        For Each kare As Control In tlp_izgara.Controls
            kare.Text = ""
            kare.BackColor = Color.White
        Next
        For Each panel As Control In {flp_satir1, flp_satir2, flp_satir3}
            For Each tus As Control In panel.Controls
                tus.BackColor = SystemColors.Control
            Next
        Next
        lbl_durum.Text = ""
        sure_baslat()
    End Sub

    Private Sub btn_yeni_oyun_Click(sender As Object, e As EventArgs) Handles btn_yeni_oyun.Click
        yeni_oyun()
    End Sub

    Private Sub btn_tahmin_Click(sender As Object, e As EventArgs) Handles btn_tahmin.Click
        Dim tahmin As String
        Dim sutun As Integer
        Dim satir As Integer
        Dim kare As Control
        Dim harf As String
        Dim i As Integer
        Dim k As Integer
        Dim j As Integer
        Dim bulundu As Boolean
        Dim eslesti(4) As Boolean

        If oyun_bitti = True Then
            Exit Sub
        End If
        tahmin = txt_tahmin.Text.ToUpper(New Globalization.CultureInfo("tr-TR"))
        If tahmin.Length < 5 Or tahmin.Length > 5 Then
            lbl_durum.Text = "kelime 5 harf olmalı"
            Exit Sub
        End If
        For i = 0 To 4
            sutun = i
            satir = deneme_sayisi
            kare = tlp_izgara.GetControlFromPosition(sutun, satir)
            harf = tahmin(i)
            kare.Text = harf
        Next
        For i = 0 To 4
            eslesti(i) = False
        Next

        For k = 0 To 4
            satir = deneme_sayisi
            sutun = k
            kare = tlp_izgara.GetControlFromPosition(sutun, satir)
            If tahmin(k) = gizli_kelime(k) Then
                kare.BackColor = Color.LimeGreen
                eslesti(k) = True
            End If
        Next
        For k = 0 To 4
            sutun = k
            satir = deneme_sayisi
            kare = tlp_izgara.GetControlFromPosition(sutun, satir)


            If tahmin(k) <> gizli_kelime(k) Then
                bulundu = False

                For j = 0 To 4
                    If eslesti(j) = False AndAlso tahmin(k) = gizli_kelime(j) Then
                        kare.BackColor = Color.Gold
                        eslesti(j) = True
                        bulundu = True
                        Exit For
                    End If
                Next


                If bulundu = False Then
                    kare.BackColor = Color.DarkGray
                End If
            End If
        Next
        For k = 0 To 4
            harf = tahmin(k)
            If gizli_kelime.Contains(harf) = False Then
                tusu_griye_boya(harf)
            End If
        Next
        If tahmin = gizli_kelime Then
            lbl_durum.Text = "tebrikler " & (deneme_sayisi + 1) & " denemede buldun"
            oyun_bitti = True
            tmr_sure.Stop()
            Exit Sub
        End If
        deneme_sayisi = deneme_sayisi + 1
        txt_tahmin.Text = ""
        If deneme_sayisi = 6 Then
            lbl_durum.Text = "kaybettin, kelime: " & gizli_kelime
            oyun_bitti = True
            tmr_sure.Stop()
        End If
    End Sub
    Private Sub sure_baslat()
        tmr_sure.Stop()
        Select Case cmb_zorluk.SelectedIndex
            Case 0
                lbl_sure.Text = "süresiz"
                Exit Sub

            Case 1
                kalan_sure = 180

            Case 2
                kalan_sure = 90
        End Select
        lbl_sure.Text = "süre: " & kalan_sure
        tmr_sure.Start()
    End Sub

    Private Sub tmr_sure_Tick(sender As Object, e As EventArgs) Handles tmr_sure.Tick
        kalan_sure = kalan_sure - 1
        lbl_sure.Text = "süre: " & kalan_sure

        If kalan_sure = 0 Then
            tmr_sure.Stop()
            lbl_durum.Text = "süre doldu, kelime: " & gizli_kelime
            oyun_bitti = True
        End If
    End Sub

    Private Sub harf_tusu_Click(sender As Object, e As EventArgs) Handles Button1.Click, Button2.Click, Button3.Click, Button4.Click, Button5.Click, Button6.Click, Button7.Click, Button8.Click, Button9.Click, Button10.Click, Button11.Click, Button12.Click, Button13.Click, Button14.Click, Button15.Click, Button16.Click, Button17.Click, Button18.Click, Button19.Click, Button20.Click, Button21.Click, Button23.Click, Button24.Click, Button25.Click, Button26.Click, Button27.Click, Button28.Click, Button29.Click, Button30.Click
        Dim tus As Button
        Dim kelime_uzunluk As Integer
        If oyun_bitti = True Then
            Exit Sub
        End If
        tus = CType(sender, Button)
        kelime_uzunluk = txt_tahmin.Text.Length
        If kelime_uzunluk < 5 Then
            txt_tahmin.Text = txt_tahmin.Text & tus.Text
        End If
    End Sub

    Private Sub btn_gir_Click(sender As Object, e As EventArgs) Handles btn_gir.Click
        btn_tahmin.PerformClick()
    End Sub

    Private Sub btn_sil_Click(sender As Object, e As EventArgs) Handles btn_sil.Click
        Dim yazi As String
        If oyun_bitti = True Then
            Exit Sub
        End If
        yazi = txt_tahmin.Text
        If yazi.Length > 0 Then
            txt_tahmin.Text = yazi.Substring(0, yazi.Length - 1)
        End If
    End Sub
    Private Sub tusu_griye_boya(harf As String)
        For Each panel As Control In {flp_satir1, flp_satir2, flp_satir3}
            For Each tus As Control In panel.Controls
                If tus.Text = harf Then
                    tus.BackColor = Color.DarkGray
                End If
            Next
        Next
    End Sub

    Private Sub cmb_zorluk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_zorluk.SelectedIndexChanged
        yeni_oyun()
    End Sub
End Class
