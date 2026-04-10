namespace WpfGradesCenter.ViewModels
{
    /// <summary>Plain data transferred between GradeHeaderDialog and ClassTableViewModel.</summary>
    public record GradeHeaderData(DateOnly Date, string Description, double Weight);
}
