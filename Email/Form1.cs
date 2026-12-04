using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.IO;

namespace Email
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private readonly List<string> dsTepDinhKem = new List<string>();

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btn_sendMail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_mailFrom.Text) || string.IsNullOrEmpty(txt_Pass.Text) || string.IsNullOrEmpty(txt_mailTo.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email gửi, Mật khẩu ứng dụng và Email nhận.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btn_sendMail.Enabled = false;
                var thu = new MimeMessage();
                thu.From.Add(MailboxAddress.Parse(txt_mailFrom.Text));
                thu.To.Add(MailboxAddress.Parse(txt_mailTo.Text));
                thu.Subject = txt_Title.Text;

                var than = new BodyBuilder
                {
                    TextBody = rtb_Email.Text
                };

                foreach(string file in dsTepDinhKem)
                {
                    if (File.Exists(file))
                    {
                        than.Attachments.Add(file);
                    }
                }

                thu.Body = than.ToMessageBody();
                using (var may = new SmtpClient())
                {
                    await may.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await may.AuthenticateAsync(txt_mailFrom.Text, txt_Pass.Text);
                    await may.SendAsync(new SendRequest(thu));
                    await may.DisconnectAsync(true);
                }
                lb_status.Text = "Gửi thành công!";

            }
            catch (AuthenticationException)
            {
                lb_status.Text = "Xác thực thất bại!";
                MessageBox.Show("Sai địa chỉ email hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SmtpCommandException smtpex)
            {
                lb_status.Text = "Gửi thất bại (Lỗi Smtp).";
                MessageBox.Show($"Lỗi giao thức Smtp ({smtpex.StatusCode}): {smtpex.Message}", "Lỗi gửi thư", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
            catch (Exception ex)
            {
                lb_status.Text = "Gửi thất bại.";
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btn_sendMail.Enabled = true;
            }
        }

        private void btn_selectFile_Click(object sender, EventArgs e)
        {
            using(var openFileDialog = new OpenFileDialog())
                {
                openFileDialog.Title = "Chọn tệp đính kèm";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in openFileDialog.FileNames)
                    {
                        if (!dsTepDinhKem.Contains(file))
                        {
                            dsTepDinhKem.Add(file);
                        }
                    }
                    txt_File.Text = string.Join("; ", dsTepDinhKem.Select(Path.GetFileName));
                }
            }
        }

        private void btn_removeFile_Click(object sender, EventArgs e)
        {
            txt_File.Clear();
            dsTepDinhKem.Clear();
        }
    }
}
