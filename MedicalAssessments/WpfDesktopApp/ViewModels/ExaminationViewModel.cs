using Core.Contracts;
using Core.DataTransferObjects;
using Core.Entities;
using MVVMBase;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfDesktopApp.ViewModels
{
    public class ExaminationViewModel : BaseViewModel
    {

        private readonly IUnitOfWork _uow;
        private string? _svn;
        public string? SVN
        {
            get => _svn;
            set
            {
                _svn = value;
                OnPropertyChanged();
            }
        }
        private string? _firstName;
        public string? FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged();
            }
        }
        private string? _lastName;
        public string? LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<ExaminationDto> Examinations { get;} = new ObservableCollection<ExaminationDto>();
        private ExaminationDto? _selectedExamination;

        public ExaminationDto? SelectedExamination
        {
            get => _selectedExamination;
            set
            {
                _selectedExamination = value;
                if(_selectedExamination != null)
                {
                    LoadDataStream();
                }
                OnPropertyChanged();
            }
        }

        private void LoadDataStream()
        {
            DataStreams.Clear();
            foreach (var exam in ExaminationsWithDataStreams)
            {
                if(exam.ExaminationDate == SelectedExamination!.ExaminationDate)
                {
                    foreach (var item in exam.DataStreams)
                    {
                        DataStreams.Add(item);
                    } 
                }
            }
        }

        public PatientDto? Patient { get; set; }
        public int MyProperty { get; set; }
        public ObservableCollection<Examination> ExaminationsWithDataStreams { get; } = new ObservableCollection<Examination>();
        public ObservableCollection<DataStream> DataStreams { get;} = new ObservableCollection<DataStream>();
        public RelayCommand CloseWindowCommand { get; set; }
        public ExaminationViewModel(WindowController? controller, IUnitOfWork uow, PatientDto patient) : base(controller)
        {
            _uow = uow;
            Patient = patient;
            SVN = patient.SVN;
            FirstName = patient.FirstName;
            LastName = patient.LastName;
            CloseWindowCommand = new RelayCommand(
                _ => Controller!.CloseWindow(),
                _ => true);
        }

        public async Task InitializeDataAsync()
        {
            var patient = await _uow.Patients.GetPatientWithDetails(Patient!.SVN);
            var examinations = await _uow.Examinations.GetDataStreamFromExamination(patient.SVN);
            examinations.ForEach(ExaminationsWithDataStreams.Add);
            patient.Examinations.ForEach(Examinations.Add);
            await Task.CompletedTask;
        }
    }
}
