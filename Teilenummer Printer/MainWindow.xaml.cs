using DymoSDK.Implementations;
using DymoSDK.Interfaces;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;

namespace Teilenummer_Printer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string LabelObjName = "TextObject1";

        public IPrinter? Printer { get; set; }
        public IDymoLabel Label { get; set; }

        public MainWindow()
        {
            const string desiredPrinterName = "DYMO LabelWriter 450";

            InitializeComponent();

            DymoSDK.App.Init();
            Label = DymoLabel.LabelSharedInstance;

            IEnumerable<IPrinter> printers = DymoPrinter.Instance.GetPrinters();
            Printer = printers.FirstOrDefault(x => x.DriverName == desiredPrinterName);

            if (Printer == null || Printer.IsConnected == false)
            {
                MessageBox.Show($"Please connect the following printer: {desiredPrinterName}");
            }

            Label.LoadLabelFromFilePath("Teilenummer v3.dymo");

            ReadCurrentLabelText();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Printer == null)
                return;

            var label = Label.GetLabelObject(LabelObjName);
            Label.UpdateLabelObject(label, PrintText.Text);
            Label.Save("Teilenummer v3.dymo");

            DymoPrinter.Instance.PrintLabel(Label, Printer.Name, copies: Convert.ToInt32(PrintCount.NUDTextBox.Text));
        }

        private void ReadCurrentLabelText()
        {
            var doc = new XmlDocument();
            doc.LoadXml(Label.XMLContent);

            var node = doc.SelectSingleNode("//DesktopLabel/DYMOLabel/DynamicLayoutManager/LabelObjects/TextObject/FormattedText/LineTextSpan/TextSpan/Text");

            if (node == null)
                return;

            PrintText.Text = node.InnerText;
        }
    }
}