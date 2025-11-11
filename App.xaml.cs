namespace jcaillaguaS5online
{
    public partial class App : Application
    {
        public static Utils.PersonRepo perosnRepository {  get; set; }
        public App(Utils.PersonRepo _personRepo)
        {

            InitializeComponent();
            perosnRepository = _personRepo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}