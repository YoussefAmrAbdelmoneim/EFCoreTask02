namespace EFCoreTask02.models
{
    internal class TopicModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<CourseModel> courses { get; set; } = null;
    }
}
