using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Diagnostics;

namespace GUIForExamScrambler
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChoosePdfButton_Click(object sender, RoutedEventArgs e)
        {
            // Create OpenFileDialog
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.DefaultExt = ".pdf";
            dlg.Filter = "PDF Files (*.pdf)|*.pdf";
            dlg.Title = "Select a PDF file";

            // Show dialog
            bool? result = dlg.ShowDialog();

            if (result == true)
            {
                string sourceFilePath = dlg.FileName;
                string fileName = "test.pdf"; // Changed file name to "test.pdf"

                // Get current working directory
                string currentDir = Environment.CurrentDirectory;

                // Go one directory up and then into "Scrambled"
                string targetDir = System.IO.Path.GetFullPath(System.IO.Path.Combine(currentDir, @"..\..\..\input\"));

                // Ensure the target directory exists
                System.IO.Directory.CreateDirectory(targetDir);

                // Build the destination file path
                string destFilePath = System.IO.Path.Combine(targetDir, fileName);

                try
                {
                    // Move the file (overwrite if exists)
                    if (System.IO.File.Exists(destFilePath))
                    {
                        System.IO.File.Delete(destFilePath);
                    }
                    System.IO.File.Copy(sourceFilePath, destFilePath);

                    // Show the file path in the text box (assumes a TextBox named PdfPathTextBox exists)
                    PdfPathTextBox.Text = sourceFilePath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ScrambleButton_Click(object sender, RoutedEventArgs e)
        {
            string exePath = System.IO.Path.GetFullPath(@"..\..\..\main.exe");
            string exeDir = System.IO.Path.GetDirectoryName(exePath);

            var psi = new ProcessStartInfo
                          {
                              FileName = exePath,
                              WorkingDirectory = exeDir
                          };
            Process shufflerProc = Process.Start(psi);
            if (shufflerProc != null)
            {
                shufflerProc.WaitForExit();
                MessageBox.Show("Scrambling completed!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                string scrambledFilePath = System.IO.Path.Combine(exeDir, "output", "test_shuffled.pdf");
                Process.Start(scrambledFilePath);
            }
            else
            {
                MessageBox.Show("Failed to start the scrambling process.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
