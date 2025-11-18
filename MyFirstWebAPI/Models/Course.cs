namespace MyFirstWebAPI.Models
{
    public class Course
    {
        public int CourseID {  get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }
        public Course() { }
        public Course(int courseID, string title, int credits)
        {
            CourseID = courseID;
            Title = title;
            Credits = credits;
        }
    }
}
