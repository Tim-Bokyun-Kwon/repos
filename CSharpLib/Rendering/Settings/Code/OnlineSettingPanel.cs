using M3.Dal.Entity;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.WebApiClient;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Settings
{
    public class OnlineSettingPanel
    {
        private Popup fPopupFrame;
        private DalEntity m_entity;
        private Panel m_parentPanel;
        private Grid m_body;
        private Grid_Entity m_gridEnity;
        private byte[] m_file;

        public OnlineSettingPanel(DalEntity entity, Panel parentPanel)
        {
            m_entity = entity.Clone();
            m_parentPanel = parentPanel;
        }

        public async Task Initialize()
        {
            var main = Application.Current.MainWindow;
            fPopupFrame = new Popup();
            fPopupFrame.Width = Math.Max(800, main.Width * 0.7);
            fPopupFrame.Height = 800;
            fPopupFrame.VerticalOffset = 100;
            fPopupFrame.HorizontalOffset = main.Left + 100;
            fPopupFrame.Placement = PlacementMode.RelativePoint;
            foreach (var field in m_entity.Fields.Values)
            {
                field.IsVisible = false;
            }

            m_entity.Fields["NAME"].IsVisible = true;
            m_entity.Fields["PRICE"].IsVisible = true;
            m_entity.Fields["IsActive"].IsVisible = true;
            m_entity.Fields["IsSoldOut"].IsVisible = true;
            m_entity.Fields["DESCRIPTION"].IsVisible = true;

            await InitMenu();
        }

        private async Task InitMenu()
        {
            DalWebEntity_Manager client = new DalWebEntity_Manager();
            string tableData = await client.GetEntity(m_entity.TableName, m_entity.Key);
            if (!string.IsNullOrEmpty(tableData))
            {
                var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(tableData);
                foreach (var nv in data)
                {
                    if (nv.Key == nameof(DalEntity))
                        continue;
                    else
                    {
                        m_entity.Fields[nv.Key].ValueAsString = nv.Value;
                    }
                }
            }
        }

        private void RenderBody()
        {
            m_body = new Grid();

            Border border = new Border();
            border.Background = new SolidColorBrush(Colors.White);
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            border.CornerRadius = new CornerRadius(5);
            border.Child = m_body;

            Grid.SetRow(border, 0);
            Grid.SetColumn(border, 0);
            StackPanel contentBody = new StackPanel();

            GridEntityInfo info = new GridEntityInfo()
            {
                Entity = m_entity,
                UpdateToDB = false,
                UpdateHandler = UpdateOnlineEntity_Click,
            };

            m_gridEnity = new Grid_Entity(info);
            contentBody.Children.Add(m_gridEnity.RenderHeader());
            Grid menuGrid = m_gridEnity.Rendering();
            contentBody.Children.Add(menuGrid);

            contentBody.Children.Add(Gen_Grid.GenEmptyRow(20));

            Button selectImage = new Button() { Content = "Select Menu Image", Height = 35, FontSize = 15, Margin = new Thickness(5), Background = new SolidColorBrush(Colors.LightPink), Width = 200 };
            selectImage.Click += SelectFile_Click;
            selectImage.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            GridInfo selectInfo = new GridInfo() { Component = selectImage, Width = 1 };

            TextBlock imageFilePath = new TextBlock { Height = 50, FontSize = 20, Margin = new Thickness(5), Foreground = new SolidColorBrush(Colors.LightBlue), VerticalAlignment = VerticalAlignment.Center };
            GridInfo filePathInfo = new GridInfo() { Component = imageFilePath, Width = 3 };

            Button uploadImage = new Button() { Content = "Upload To Server", Height = 35, FontSize = 15, Margin = new Thickness(5), Background = new SolidColorBrush(Colors.LightPink), Width = 200 };
            uploadImage.Click += UploadToServer_Click;
            uploadImage.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            GridInfo uploadInfo = new GridInfo() { Component = uploadImage, Width = 1 };

            Grid uploadGrid = Gen_Grid.RenderGrid(new List<GridInfo>() { selectInfo, filePathInfo, uploadInfo });
            contentBody.Children.Add(uploadGrid);

            Button close = new Button() { Content = "Close", Height = 50, FontSize = 20, Margin = new Thickness(5), Background = new SolidColorBrush(Colors.LightBlue), Width = 200 };
            close.Click += Close_Click;
            close.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;

            GridInfo saveInfo = new GridInfo() { Component = close };

            Grid btns = Gen_Grid.RenderGrid(new List<GridInfo>() { saveInfo });
            contentBody.Children.Add(btns);

            m_body.Children.Add(contentBody);

            fPopupFrame.Child = border;
        }

        private void SelectFile(Button uploadBtn)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png)|*.png";
            openFileDialog.FilterIndex = 1;

            if (openFileDialog.ShowDialog() == true)
            {
                // Get the path of specified file
                string filePath = openFileDialog.FileName;

                // Read the contents of the file into a stream
                var file = openFileDialog.OpenFile();
                using (MemoryStream ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    m_file = ms.ToArray();
                }

                if (uploadBtn.Parent is Grid parent)
                {
                    var txtBox = parent.Children.OfType<TextBlock>().FirstOrDefault();
                    if (txtBox != null)
                    {
                        txtBox.Text = filePath;
                    }
                }
            }
        }

        private void UploadToServer_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SelectFile_Click(object sender, RoutedEventArgs e)
        {
            SelectFile(sender as Button);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        public async Task Render()
        {
            await Initialize();
            RenderBody();
            m_parentPanel.IsEnabled = false;
            fPopupFrame.IsOpen = true;
        }

        public void Close()
        {
            fPopupFrame.IsOpen = false;
            m_parentPanel.IsEnabled = true;
        }


        private async void UpdateOnlineEntity_Click(object aSender, object anInfo, object entityInfo, RoutedEventArgs e)
        {
            m_gridEnity.UpdateFields();
            DalWebEntity_Manager client = new DalWebEntity_Manager();

            string content = m_entity.ToJson() as string;
            bool result = await client.UpdateEntity(content);
            if (!result)
            {
                BTN_Entity btn = aSender as BTN_Entity;
                btn.Background = new SolidColorBrush(Colors.Red);
            }
        }
    }
}
