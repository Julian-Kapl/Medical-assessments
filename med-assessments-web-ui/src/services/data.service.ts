import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { find, Observable } from 'rxjs';
import { Examination } from '../app/model';

@Injectable({
  providedIn: 'root'
})
export class DataService {

  baseUrl = 'http://localhost:5000/api';

  constructor(private httpClient: HttpClient) {
  }
  getAllExaminations(withoutFindingsOnly :boolean = true): Observable<Examination[]> {
    const params = new HttpParams().set('withoutFindingsOnly', withoutFindingsOnly.toString());
    return this.httpClient.get<Examination[]>(`${this.baseUrl}/examinations`, { params });
  }

  getExaminationDetails(id:number): Observable<Examination> {
    return this.httpClient.get<Examination>(`${this.baseUrl}/examinations/${id}`)
  }

  patchExamination(id:number, findings:string, doctorId:number) {
    return this.httpClient.patch(`${this.baseUrl}/examinations/${id}`, { findings, doctorId });
  }
}
