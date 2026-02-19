namespace MediaPlayer.Models
{
    public class Song
    {
        public string Title { get; set; }
        public string FilePath { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }
}
