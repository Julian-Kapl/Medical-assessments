export interface DataStream {
  id: number,
  name: string,
  values: number[],
  width: number,
  height: number
  top: number,
  bottom: number,
}


export interface Examination {
  id: number;
  examinationDate: Date
  ssid: string,
  firstName: string,
  lastName: string,
  dataStreams: DataStream[]
  doctorId?: number,
  findingsDate?: Date,
  findings?: string,
}
