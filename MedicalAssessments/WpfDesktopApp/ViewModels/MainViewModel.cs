using Core;
using Core.Contracts;
using Core.DataTransferObjects;
using Microsoft.Win32;
using MVVMBase;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDesktopApp.Views;

namespace WpfDesktopApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IUnitOfWork _uow;
        public ObservableCollection<PatientDto> Patients { get; set; } = new ObservableCollection<PatientDto>();
        private PatientDto? _selectedPatient;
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

        private bool _patientsWithoutName = false;
        public bool PatientsWithoutName
        {
            get
            {
                return _patientsWithoutName;
            }
            set
            {
                _patientsWithoutName= value;
                OnPropertyChanged();
            }
        }
        public PatientDto? SelectedPatient
        {
            get => _selectedPatient;
            set
            {
                _selectedPatient = value;
                if(_selectedPatient != null)
                {
                    FirstName = _selectedPatient.FirstName;
                    LastName = _selectedPatient.LastName;
                }
                OnPropertyChanged();
            }
        }
        public RelayCommand ChangeCommand { get; set; }
        public RelayCommand FilterCommand { get; set; }
        public RelayCommand ImportCommand { get; set; }
        public RelayCommand DetailsCommand { get; set; }
        public MainViewModel(WindowController? controller, IUnitOfWork uow) : base(controller)
        {
            _uow = uow;
            ChangeCommand = new RelayCommand(
                async _ => await ChangePatient(),
                _ => SelectedPatient != null && Changes());
            FilterCommand = new RelayCommand(
                async _ => await InitializeDataAsync(),
                _ => true);
            ImportCommand = new RelayCommand(
                async _ => await ImportMedicalDataAsync(),
                _ => true);
            DetailsCommand = new RelayCommand(
                async _ => await OpenDiaglogDetails(),
                _ => SelectedPatient != null);

        }

        private async Task OpenDiaglogDetails()
        {
            var controller = new WindowController(new ExaminationWindow());
            var viewModel = new ExaminationViewModel(controller, _uow, SelectedPatient!);
            await viewModel.InitializeDataAsync();
            controller.ShowDialog(viewModel);
            await InitializeDataAsync();
        }

        private async Task ImportMedicalDataAsync()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter  = "Csv file (*.csv)|*.csv";
            if(dialog.ShowDialog() == true)
            {
                var examiantion = await Core.ImportController.ReadExaminationFromCsvAsync(dialog.FileName, _uow);
                await _uow.Examinations.AddAsync(examiantion);
                await _uow.SaveChangesAsync();
            }
            await InitializeDataAsync();
        }

        private async Task ChangePatient()
        {
            var patient = await _uow.Patients.GetPatientWithSVNAsync(SelectedPatient!.SVN);
            if(patient != null)
            {
                patient.FirstName = FirstName;
                patient.LastName = LastName;
                await _uow.SaveChangesAsync();
            }
            await InitializeDataAsync();
        }

        private bool Changes()
        {
            return SelectedPatient!.FirstName != FirstName || SelectedPatient.LastName != LastName;
        }

        public async Task InitializeDataAsync()
        {
            Patients.Clear();
            var patients = await _uow.Patients.GetAllPatientsAsync(PatientsWithoutName);
            patients.ForEach(Patients.Add);
        }
    }
}
