'--------------------------------------------------------------------------------------------------
' About form
'    © 2026 Remus Rigo
'       v1.1.20261025
'--------------------------------------------------------------------------------------------------
Public Class frmAbout

   '-----------------------------------------------------------------------------------------------
   ' LoadImage: Load an image from the assembly resources. Return Nothing if the resource is missing.
   ' The Bitmap copy no longer needs the stream, so both the stream and the decoded image are disposed.
   Private Shared Function LoadImage(name As String) As Image
      Using res = GetType(frmAbout).Assembly.GetManifestResourceStream(name)
         If res Is Nothing Then Return Nothing
         Using img = Image.FromStream(res)
            Return New Bitmap(img)
         End Using
      End Using
   End Function

   Private Sub frmAbout_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lblTitle.Text = AppData.appName
      lblVer.Text = AppData.appVersion & "." & AppData.appBuild
      lnkLblGitHub.Text = AppData.appLink
      lnkLblGitHub.Links.Add(0, lnkLblGitHub.Text.Length, "https://github.com/RemusRigo/")

      imgPayPal.Image = LoadImage("PayPal.png")
      imgRevolut.Image = LoadImage("Revolut.png")
   End Sub

   Private Sub lnkLblGitHub_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLblGitHub.LinkClicked
      Process.Start(New ProcessStartInfo("https://github.com/RemusRigo/") With {.UseShellExecute = True})
   End Sub

   Private Sub imgPayPal_Click(sender As Object, e As EventArgs) Handles imgPayPal.Click
      Process.Start(New ProcessStartInfo("https://paypal.me/remusrigo") With {.UseShellExecute = True})
   End Sub

   Private Sub imgRevolut_Click(sender As Object, e As EventArgs) Handles imgRevolut.Click
      Process.Start(New ProcessStartInfo("https://revolut.me/remusrigo") With {.UseShellExecute = True})
   End Sub


End Class