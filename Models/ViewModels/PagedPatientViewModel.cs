using System.Collections.Generic;

namespace MedicalApp.Models.ViewModels
{
    public class PagedPatientViewModel
    {
        public List<PatientViewModel> Patients { get; set; } = new List<PatientViewModel>();
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public string SearchTerm { get; set; }
        public string SortBy { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
