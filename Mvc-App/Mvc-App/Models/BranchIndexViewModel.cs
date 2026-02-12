namespace Mvc_App.Models
{
    public class BranchIndexViewModel
    {
        public BranchMast NewBranch { get; set; } = new();
        public List<BranchListView> BranchList { get; set; } = new();
    }
}
