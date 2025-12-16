import { Component, ElementRef, Input, ViewChild } from '@angular/core';
import { DataStream } from '../model';

@Component({
  selector: 'app-examination-data-stream',
  standalone: true,
  imports: [],
  templateUrl: './examination-data-stream.component.html',
  styleUrl: './examination-data-stream.component.css'
})
export class ExaminationDataStreamComponent {
  constructor() {
  }

  @ViewChild("examinationCanvas", { static: false }) examinationCanvas!: ElementRef;
  context!: CanvasRenderingContext2D;
  canvasSize = { width: 500, height: 500 };
  @Input() stream!: DataStream;

  ngAfterViewInit(): void {
    const canvasEl: HTMLCanvasElement = this.examinationCanvas.nativeElement;
    this.canvasSize.width = canvasEl.width;
    this.canvasSize.height = canvasEl.height;
    this.context = canvasEl.getContext("2d") as CanvasRenderingContext2D;
    this.clear();
    this.renderDataStream(this.stream);
  }

  clear() {
    this.examinationCanvas.nativeElement.width = this.canvasSize.width;
    this.examinationCanvas.nativeElement.height = this.canvasSize.height;
    this.context.strokeStyle = "#FF0000";
    this.context.lineWidth = 1;
    this.context.clearRect(0, 0, this.canvasSize.width, this.canvasSize.height);
  }

  renderDataStream(dataStream: DataStream) {

    // how to draw a line from (0,0) to client size  in red color
    this.context.beginPath();
    this.context.moveTo(0, 0);
    this.context.lineTo(this.canvasSize.width, this.canvasSize.height);
    this.context.stroke();
    this.context.closePath();

    const offsetY = -dataStream.bottom;
    const scaleFactorX = this.canvasSize.width / dataStream.width;
    const scaleFactorY = this.canvasSize.height / dataStream.height;
    const scaleX = (x: number) => x * scaleFactorX;
    const scaleY = (y: number) => this.canvasSize.height - (y + offsetY) * scaleFactorY;
  };
}
