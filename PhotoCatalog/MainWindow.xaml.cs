using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhotoCatalog
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PhotoCtx ctx;
        private CollectionViewSource imagesViewSource;

        public MainWindow()
        {
            InitializeComponent();

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Hand;
            imagesViewSource = ((System.Windows.Data.CollectionViewSource)(this.FindResource("ImagesViewSource")));
            ctx = new PhotoCtx();
            FillList();
        }

        private void ButtonFiltrarOnClick(object sender, RoutedEventArgs e)
        {
            FillList();
        }

        private void FillList()
        {
            ctx.Database.Log += s => Debug.WriteLine(s);
            imagesViewSource.Source =
                ctx.Images.Where(i => i.MOSTRAR != false && 
                (textBoxFiltro.Text == "" || i.DIRECTORY.ToLower().Contains(textBoxFiltro.Text.ToLower())))
                .Take(1000).ToList();
        }

        private void ButtonOcultarOnClick(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            try
            {
                var list = (List<Images>)imagesViewSource.Source;
                list.ForEach(i => i.MOSTRAR = false);
                ctx.SaveChanges();
                FillList();
            }
            finally
            {
                this.Cursor = Cursors.Hand;
            }
        }

        private void UIElementOnMouseUp(object sender, MouseButtonEventArgs e)
        {
            var image = sender as Image;
            if (image != null)
            {
                var i = (Images) image.DataContext;
                Process.Start(i.DIRECTORY);
            }
        }
    }
}
