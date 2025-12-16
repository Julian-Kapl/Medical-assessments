import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { DataService } from '../../services/data.service';
import { Examination } from '../model';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ExaminationDataStreamComponent } from "../examination-data-stream/examination-data-stream.component";

@Component({
  selector: 'app-examination-overview',
  imports: [FormsModule, CommonModule],
  templateUrl: './examination-overview.component.html',
  styleUrl: './examination-overview.component.css'
})
export class ExaminationOverviewComponent implements OnInit {
  constructor(
    private router: Router,
    private dataService: DataService) {
  }
  examinations: Examination[] =[];
  withoutFindingsOnly :boolean = false;
  ngOnInit(): void {
    this.loadData();
  }
  loadData() {
    this.dataService.getAllExaminations(this.withoutFindingsOnly).subscribe((data: Examination[]) => {
      this.examinations = data;
    })
  }
  loadExamination(id:number){
    this.router.navigate(["/examination-findings",id]);
  }




}
