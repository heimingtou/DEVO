using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class sendEmail : MonoBehaviour
{
    // Start is called before the first frame update
    public TMP_InputField inputField;
    public GameObject popup;
    public TMP_Text statusText;
    public GameObject btn;
    private string senderEmail = "haminhtho175@gmail.com";
    private string appPassword = "ytvt yjun npsm edpv"; // 16 ký tự mật khẩu ứng dụng

    public void SendWish()
    {
        string content = inputField.text;
        if (string.IsNullOrEmpty(content))
        {
            statusText.text = "Vui lòng nhập lời chúc!";
            return;
        }

        // Chạy trong một Thread khác để không làm lag game khi đang gửi
        statusText.text = "Đang gửi...";

        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(senderEmail);
            mail.To.Add(senderEmail); // Gửi về chính mail mình để nhận lời chúc
            mail.Subject = "Kỷ niệm 20 năm SE: Lời chúc từ người chơi";
            mail.Body = "Lời chúc: " + content;

            SmtpClient smtpServer = new SmtpClient("smtp.gmail.com");
            smtpServer.Port = 587;
            smtpServer.Credentials = (ICredentialsByHost)new NetworkCredential(senderEmail, appPassword);
            smtpServer.EnableSsl = true;

            // Quan trọng cho Android: Chấp nhận mọi chứng chỉ bảo mật
            ServicePointManager.ServerCertificateValidationCallback =
                delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                { return true; };

            smtpServer.Send(mail);

            statusText.text = "Cảm ơn bạn đã gửi lời chúc!";
            Invoke("HidePopup", 1.0f);
        }
        catch (System.Exception e)
        {
            statusText.text = "Gửi thất bại. Hãy kiểm tra mạng!";
            Debug.LogError("Email Error: " + e.Message);
        }
    }

    void HidePopup()
    {
        popup.SetActive(false);
        btn.SetActive(true);
    }

    public void GoChoseGun()
    {
        SceneManager.LoadScene("ChoseGun");
    }
}
