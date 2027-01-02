using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BACKGROUND.BACKGROUND_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.LABELS.LABEL_DEFAULTS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.LIFE_STUDY_VIEW.LIFE_MAIN_VIEW;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LIFE_STUDY_SERVICES.THE_BIBLE;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BORDER.BORDER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS.ENTRY_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.AUDIO_SERVICES;

namespace EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.LIFE_STUDY_VIEW.LIFE_SELECTION_VIEW
{
    public partial class Life_Selection_View01 : ContentPage
    {
        private Background_Default01 Background_D01 = new Background_Default01();
        private static string[] data01 = new string[100];
        private static Button01_Default Button01_D01 = new Button01_Default();
        private static Border01_Default border01_D01 = new Border01_Default();
        private static Image01_Default Image01_D01 = new Image01_Default();
        private static Labels01_Default Labels01_D01 = new Labels01_Default();
        private static string menu_string = $"Read the Bible\n" +
                                    $"audio book of the Bible\n" +
                                    $"questions about the Bible\n" +
                                    $"write your thoughts\n" +
                                    $"speech to text thoughts\n" +
                                    $"listen to past recorded thoughts\n" +
                                    $"read past recorded thoughts\n";

        private static string[] menu_array01 = menu_string.Split("\n");
        private static Button_Animation01 Button_A01 = new Button_Animation01();
        private static Picker01_Animation Picker01_A01 = new Picker01_Animation();
        private static Audio_Services01 Audio_Serv01 = new Audio_Services01();
        private static Entrys01_Default Entrys01_D01 = new Entrys01_Default();
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static File_Manger02 File_M02 = new File_Manger02();
        private static Picker01_Default Picker01_D = new Picker01_Default();
        private static Dictionary<string, Action> _commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        private static string book01 = string.Empty;
        private static File_Servicesr01 File_Serv01 = new File_Servicesr01();
        private static string filepath = File_Helper01.SavedTextDirectory01[(int)File_Helper01.SavedTextDirectory_strings.mytextfile01].Trim();
        private static bool content_bool = true;
        private static string content_string = string.Empty;

        public Life_Selection_View01()
        {

            InitializeComponent();
            load_Selection_View01();
            book01 = File_Manger01.The_Bible_KJV;
        }
        private void load_Selection_data01()
        {
            string procedure = menu_array01[picker01.SelectedIndex].Trim();
            switch (procedure)
            {

                case "Read the Bible":
                    _commands.Add(procedure, Read_the_Bible);
                    break;
                case "audio book of the Bible":
                    _commands.Add(procedure, audio_book_of_the_Bible);
                    break;
                case "questions about the Bible":
                    _commands.Add(procedure, questions_about_the_Bible);
                    break;
                case "write your thoughts":
                    _commands.Add(procedure, write_your_thoughts);
                    break;
                //     case "speech to text thoughts":
                //     _commands.Add(procedure, speech_to_text_thoughts);
                //    break;
                case "listen to past recorded thoughts":
                    _commands.Add(procedure, listen_to_past_recorded_thoughts);
                    break;
                case "read past recorded thoughts":
                    _commands.Add(procedure, read_past_recorded_thoughts);
                    break;

            }

        }

        private void Read_the_Bible()
        {
            label01.IsVisible = true;
            label01.Text = book01;
        }
        private async void audio_book_of_the_Bible()
        {
            label01.IsVisible = true;
            label01.Text = book01;
            await TextToSpeech.Default.SpeakAsync(book01);
        }
        private void questions_about_the_Bible()
        {

            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (File_Serv01.write_to_texfile01(filepath, entry01.Text, out data01[24]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = "not yet developed";

                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = data01[24];
                }


            }
            else
            {
                label01.IsVisible = true;
                label01.Text = data01[23];
            }

        }

        private void write_your_thoughts()
        {

            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (File_Serv01.write_to_texfile01(filepath, entry01.Text, out data01[24]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text += data01[24];
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.Text = data01[23];
            }

        }
        private void Speak_your_thoughts()
        {
            label01.IsVisible = true;
            label01.Text = "not yet develop";
        }
        private async void listen_to_past_recorded_thoughts()
        {
            content_bool = File_Serv01.Read_Document01(filepath, out data01[50]);
            if (content_bool == true)
            {
                label01.IsVisible = true;
                content_string = data01[50];
                label01.Text = content_string;
                await TextToSpeech.Default.SpeakAsync(content_string);
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = content_string;
            }

        }
        private void read_past_recorded_thoughts()
        {
            content_bool = File_Serv01.Read_Document01(filepath, out data01[50]);
            if (content_bool == true)
            {
                label01.IsVisible = true;
                content_string = data01[50];
                label01.Text = content_string;
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = content_string;
            }
        }
        private void load_Selection_View01()
        {
            Background_D01.background01(this);
            load_default_view();
            Image01_D01.image01(image01);
            image01.Source = File_M02.source[(int)File_Manger02.image_index01.Easy_Callender_page_1];
            Entrys01_D01.Entrys02(entry01);
            border01_D01.border008(border01);
            border01_D01.border002(border02);
            border01_D01.border008(border03);
            Picker01_D.picker01(picker01);
            Labels01_D01.label09(label01);
            Button01_D01.button03(button01);
            Button01_D01.button03(button02);
            Button01_D01.button03(button03);
            Button01_D01.button03(button04);
            Button01_D01.button03(button05);
            Button01_D01.button03(button06);
            button01.Clicked += button01_clicked;
            button02.Clicked += button02_clicked;
            button03.Clicked += button03_clicked;
            button04.Clicked += button04_clicked;
            button05.Clicked += OnClearClicked;
            button06.Clicked += OnSavedClicked;
            button01.Text = "ok";
            button02.Text = "back";
            button03.Text = "Start Speeking";
            button04.Text = "Stop Recording";
            button05.Text = "clear";
            button06.Text = "Save";
            picker01.SelectedIndexChanged += Picker01_SelectedIndexChanged;
            picker01.ItemsSource = menu_array01.ToList();
            picker01.Title = "Select";
        }

        private void Picker01_SelectedIndexChanged(object? sender, EventArgs e)
        {

            switch (menu_array01[picker01.SelectedIndex])
            {
                case "Read the Bible":
                    load_default_view();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;

                    break;
                case "audio book of the Bible":
                    load_default_view();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;
                    break;
                case "questions about the Bible":
                    load_default_view01();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;
                    entry01.Placeholder = "Thoughts";
                    break;
                case "write your thoughts":
                    load_default_view01();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;
                    entry01.Placeholder = "Thoughts";
                    break;
                case "speech to text thoughts":
                    load_default_view02();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;
                    break;
                case "listen to past recorded thoughts":
                    load_default_view();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;
                    break;
                case "read past recorded thoughts":
                    load_default_view();
                    label01.Text = string.Empty;
                    entry01.Text = string.Empty;
                    break;

            }
        }

        private void load_default_view()
        {
            label01.IsVisible = false;
            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            button03.IsVisible = false;
            button04.IsVisible = false;
            button05.IsVisible = false;
            button06.IsVisible = false;
        }
        private void load_default_view01()
        {
            label01.IsVisible = false;
            border01.IsVisible = true;
            border02.IsVisible = true;
            border03.IsVisible = true;
            button03.IsVisible = false;
            button04.IsVisible = false;
            button05.IsVisible = false;
            button06.IsVisible = false;
        }
        private void load_default_view02()
        {
            label01.IsVisible = false;
            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            button03.IsVisible = true;
            button04.IsVisible = true;
            button05.IsVisible = true;
            button06.IsVisible = true;

        }
        private async Task load_Selection01()
        {
            var res = await Security_Serv01.isPicker_selected_mobile(picker01);
            if (res.success == true)
            {
                string key = menu_array01[picker01.SelectedIndex].Trim();
                load_Selection_data01();
                if (_commands.TryGetValue(key, out Action action))
                {
                    action();
                    _commands.Clear();
                }
                else
                {
                    label01.Text = $"{key} command not found";
                }
            }
            else
            {
                
                label01.Text = res.output;
            }
        }
        private async void button01_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button01);
            await load_Selection01();
        }
        private async void button02_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button02);
            await button02.Navigation.PushAsync(new Life_Main_View01());
        }
        private async void button03_clicked(object? sender, EventArgs e)
        {
            string output = await Audio_Serv01.speech_to_text_start_andriod();
            label01.IsVisible = true;
            label01.Text = $"{output}\n";
        }
        private async void button04_clicked(object? sender, EventArgs e)
        {
            string output = await Audio_Serv01.speech_to_text_end_andriod();
            label01.IsVisible = true;
            label01.Text = $"{output}\n";
        }
        private void OnClearClicked(object sender, EventArgs e)
        {
            label01.IsVisible = true;
            label01.Text = "Ready.";
        }
        private void OnSavedClicked(object sender, EventArgs e)
        {
            label01.IsVisible = true;
            if (Security_Serv01.empty_string(label01.Text, out data01[23]) == true)
            {
                if (File_Serv01.write_to_texfile01(filepath, label01.Text, out data01[24]) == true)
                {
                    label01.IsVisible = true;

                    label01.Text += $"{data01[24]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[24]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }
        }
    }
}