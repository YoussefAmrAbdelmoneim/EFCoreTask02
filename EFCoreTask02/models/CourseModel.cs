using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask02.models
{
    internal class CourseModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }
        public ICollection<StudentModel> students { get; set; } = null;
        [ForeignKey(nameof(topic.Id))]
        public int TopicId { get; set; }
        public TopicModel topic { get; set; } = null;

    }
}
