using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BACKGROUND.BACKGROUND_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.LABELS.LABEL_DEFAULTS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BORDER.BORDER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS.ENTRY_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILE_SERVICES.FILE_PICKER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILE_SERVICES.FILE_PICKER;
using Microsoft.Maui.Storage;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_ANIMATION;
using System.Collections.ObjectModel;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.DOCUMENT_MODEL.DOCUMENT_SET_MODEL;
using EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.DOCUMENT_VIEW.DOCUMENT_MAIN_VIEW;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;

namespace EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.DOCUMENT_VIEW.DOCUMENT_SELECTION_VIEW
{
    public partial class Document_Selection_View01 : ContentPage
    {
        private static string[] data01 = new string[100];
        private static Image01_Default Image01_D01 = new Image01_Default();
        private static Border01_Default border01_D01 = new Border01_Default();
        private static File_Servicesr01 File_S01 = new File_Servicesr01();
        private static Labels01_Default Labels01_D01 = new Labels01_Default();
        private static string menu_string = $"upload file\n" +
                                         $"convert image to pdf\n" +
                                         $"Convert_PDF_To_DOCX\n" +
                                         $"PDF List\n" +
                                         $"read file\n";

        private static string[] menu_array01 = menu_string.Split("\n");
        private static Picker01_Animation Picker01_A01 = new Picker01_Animation();
        private static Entrys01_Default Entrys01_D01 = new Entrys01_Default();
        private static Picker01_Default Picker01_D = new Picker01_Default();
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static File_Picker01 File_P01 = new File_Picker01();
        private static File_Manger13 File_M13 = new File_Manger13();
        private static Button01_Default Button01_D01 = new Button01_Default();
        private static File_Manger02 File_M02 = new File_Manger02();
        private Background_Default01 Background_D01 = new Background_Default01();
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        private static Button_Animation01 Button_A01 = new Button_Animation01();
        private static ObservableCollection<Document_Set_Model01> DocumentItems01 { get; set; } = new ObservableCollection<Document_Set_Model01>();
        private static string[] files = new string[100];
        private static string filepathPDF = File_Helper01.SavedPdfDirectory01[0].Trim();
        private static string filepathDOXC = File_Helper01.DOCXDirectory01.Trim();

        private static bool bool01 = false;
        public Document_Selection_View01()
        {
            InitializeComponent();
            load_Selection_View01();
        }
        private void load_Selection_View01()
        {
            load_default_view();
            Background_D01.background01(this);
            Image01_D01.image01(image01);
            image01.Source = File_M02.source[(int)File_Manger02.image_index01.Easy_Callender_page_1];
            Entrys01_D01.Entrys02(entry01);
            border01_D01.border008(border01);
            border01_D01.border008(border02);
            border01_D01.border008(border03);
            Labels01_D01.label04(label01);
            Labels01_D01.label04(label02);
            Picker01_D.picker01(picker01);
            Button01_D01.button03(button01);
            Button01_D01.button03(button02);
            Button01_D01.button03(button03);
            picker01.SelectedIndexChanged += Picker01_SelectedIndexChanged;
            picker01.ItemsSource = menu_array01.ToList();
            picker01.Title = "Select";
            button01.Clicked += button01_clicked;
            button02.Clicked += button02_clicked;
            button03.Clicked += button03_clicked;
            button01.Text = "upload";
            button02.Text = "ok";
            button03.Text = "back";
        }
        private void load_Selection_data01()
        {

            string procedure = menu_array01[picker01.SelectedIndex].Trim();
            switch (procedure)
            {
                case "upload file":
                    _commands.Add(procedure, () => { upload_file(); return Task.CompletedTask; });
                    break;
                case "convert image to pdf":
                    _commands.Add(procedure, () => { convert_image_to_pdf(); return Task.CompletedTask; });
                    break;
                case "Convert_PDF_To_DOCX":
                    _commands.Add(procedure, () => { Convert_PDF_To_DOCX(); return Task.CompletedTask; });
                    break;
                case "read file":
                    _commands.Add(procedure, () => { read_file(); return Task.CompletedTask; });
                    break;

            }
        }
        private async void upload_file()
        {
            if (bool01 == true)
            {
                label01.Text = data01[80];

            }
            else
            {
                label01.Text = "please select a document";
                await Button_A01.button_scaleto01(button01);

            }
        }
        private void PDF_List()
        {
            files = Directory.GetFiles(filepathPDF);
            for (int i = 0; i < files.Length; i++)
            {
                data01[20] += $"{i}.){files[i]}\n";
            }
            label01.Text = data01[20];

        }
        private async void read_file()
        {
            if (bool01 == true)
            {
                var file = await FilePicker.Default.PickAsync();

                string filename = file.FileName;
                string filelocation = file.FullPath;

                //    label01.Text = $"{filename}\n{filelocation}\n";

                if (File_S01.Read_Document01(filelocation.Trim(), out data01[24]) == true)
                {
                    //  label01.Text = data01[24];
                    var a = new Document_Set_Model01
                    {
                        filename = filename,
                        filelocation = filelocation,
                        filetext = data01[24]

                    };
                    DocumentItems01.Add(a);
                    CollectionView01.ItemsSource = DocumentItems01;
                }
                else
                {
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.Text = "please select a file";
            }
        }
        private async void Convert_PDF_To_DOCX()
        {
            if (bool01 == true)
            {
                if (File_M13.isPdf(data01[80], out data01[24]) == true)
                {

                    label01.Text = File_M13.Convert_PDF_To_DOCX(data01[80], filepathDOXC);
                }
                else
                {
                    label01.Text = data01[24];
                    await Button_A01.button_scaleto01(button01);
                }
            }
            else
            {
                label01.Text = "upload pdf";
                await Button_A01.button_scaleto01(button01);
            }
        }
        private async void convert_image_to_pdf()
        {
            if (bool01 == true)
            {
                if (Security_Serv01.isphoto(data01[80], out data01[23]) == true)
                {
                    label01.Text = File_M13.Convert_Images_To_PDF(data01[80], filepathPDF);
                }
                else
                {
                    label01.Text = data01[23];
                    await Button_A01.button_scaleto01(button02);
                }
            }
            else
            {
                label01.Text = "upload document";
                await Button_A01.button_scaleto01(button02);
            }
        }

        private void load_default_view()
        {


            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            border04.IsVisible = false;
            button01.IsVisible = false;
            button02.IsVisible = true;
            button03.IsVisible = true;


        }
        private void load_default_view01()
        {


            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            border04.IsVisible = false;
            button01.IsVisible = true;
            button02.IsVisible = true;
            button03.IsVisible = true;

        }
        private void load_default_view02()
        {


            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            border04.IsVisible = true;
            button01.IsVisible = true;
            button02.IsVisible = true;
            button03.IsVisible = true;


        }
        private void Picker01_SelectedIndexChanged(object? sender, EventArgs e)
        {

            switch (menu_array01[picker01.SelectedIndex])
            {

                case "upload file":
                    load_default_view01();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "convert image to pdf":
                    load_default_view01();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "Convert_PDF_To_DOCX":
                    load_default_view01();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "PDF List":
                    load_default_view01();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "read file":
                    load_default_view02();
                    break;
                default:
                    load_default_view();
                    break;

            }
        }
        private async Task load_Selection01()
        {
            var res = await Security_Serv01.isPicker_selected_mobile(picker01);
            if (res.success == true)
            {
                string key = menu_array01[picker01.SelectedIndex].Trim();
                load_Selection_data01();
                if (_commands.TryGetValue(key, out Func<Task> action))
                {
                    await action();
                    _commands.Clear();
                }
                else
                {
                    label01.Text = $"{key} command not found";
                }
            }
            else
            {
                   Picker01_A01.Picker_scaleto01(picker01);  
                label01.Text = res.output;
            }
        }


        private async void button01_clicked(object? sender, EventArgs e)
        {

            var res01 = await Security_Serv01.is_document_selected_andriod();
            if (res01.success == true)
            {
                label01.Text = res01.output;
                data01[80] = res01.output;
                bool01 = true;
                await Button_A01.button_translateto(button01);
            }
            else
            {
                bool01 = false;
                label01.Text = res01.output;
                await Button_A01.button_scaleto01(button01);

            }
        }
        private async void button02_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button02);
            await load_Selection01();
        }
        private async void button03_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button03);
            await button03.Navigation.PushAsync(new Document_Main_View01());
        }
    }
}
