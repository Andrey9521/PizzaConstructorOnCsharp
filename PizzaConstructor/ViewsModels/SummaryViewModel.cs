using CommunityToolkit.Mvvm.ComponentModel;
using PizzaConstructor.Models;
using QRCoder; // бібліотека для QR-кодів

namespace PizzaConstructor.ViewModels
{
    public partial class SummaryViewModel : ObservableObject
    {
        [ObservableProperty]
        private Order order;

        [ObservableProperty]
        private ImageSource qrCodeImage;

        public SummaryViewModel(Order order)
        {
            Order = order;
            GenerateQrCode();
        }

        private void GenerateQrCode()
        {
            
            string qrText = $"Піца: {string.Join(", ", Order.SelectedIngredients.Select(i => i.Name))}\n" +
                            $"Ціна до сплати: {Order.TotalPrice} грн";

            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new QRCode(qrData);
            var bitmap = qrCode.GetGraphic(20);

            // Перетворення у MAUI ImageSource
            //using var ms = new MemoryStream();
            //bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            //ms.Position = 0;
            //QrCodeImage = ImageSource.FromStream(() => ms);
            QrCodeImage = ImageSource.FromFile("qrcode.png");
        }
    }
}
