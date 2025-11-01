namespace Exam
{
    // الكلاس الرئيسي للسؤال
    public class Question
    {
        public int QId { get; set; }
        public string QType { get; set; }
        public string QLevel { get; set; }
        public string QText { get; set; }
        public double QMark { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public List<string> Validanswer { get; set; } = new List<string>();
      
    }
}
