namespace PiounitAdventure
{
    public class PNJ : LivingEntity
    {


        private string _text;
        public string PNJText
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                }
            }
        }

        public PNJ() : base(new())
        {
            Content = ["V"];
            Statistic.SetStatistic(StatisticsType.Health, 10);
            _text = "Hi, I'm Norbert!";
        }
    }
}
