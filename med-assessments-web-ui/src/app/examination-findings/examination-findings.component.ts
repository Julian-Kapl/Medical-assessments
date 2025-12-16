import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DataService } from '../../services/data.service';
import { ExaminationDataStreamComponent } from '../examination-data-stream/examination-data-stream.component';
import { Examination } from '../model';

@Component({
  selector: 'app-examination-overview',
  standalone: true,
  imports: [ExaminationDataStreamComponent, DatePipe, FormsModule, CommonModule],
  templateUrl: './examination-findings.component.html',
  styleUrl: './examination-findings.component.css'
})
export class ExaminationFindingsComponent {
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private dataService: DataService) {
  }
  loading:boolean = true;
  findings:string = '';
  examination: any;
  examinationId:number = 0;
  ngOnInit(): void {
    this.route.params.subscribe(params => {
      const examinationId = +params['id'];
      this.dataService.getExaminationDetails(examinationId).subscribe((data:Examination) => {
        this.examination = data;
        this.findings = this.examination.findings;
        this.examinationId = examinationId;
        this.loading = false;
      })
    });
  }

  save(){
    if (!this.examination || !this.findings || this.examination.doctorId == null) {
      console.warn('Form invalid, Abbruch save()');
      return;
    }

    console.log(this.examination.doctorId);
    this.dataService.patchExamination(this.examinationId, this.findings, this.examination.doctorId).subscribe(() => this.router.navigate(["/examinations"]));
  }
}

