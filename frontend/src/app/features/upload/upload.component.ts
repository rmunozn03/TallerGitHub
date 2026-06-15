import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ConciliacionService } from '../../core/conciliacion.service';

@Component({
  selector: 'app-upload',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatProgressBarModule],
  template: `
    <div class="upload-container">
      <mat-card class="upload-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>upload_file</mat-icon>
          <mat-card-title>Cargar JSON de Conciliación</mat-card-title>
          <mat-card-subtitle>Suba el archivo generado desde IBM i (GLBLN)</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div
            class="drop-zone"
            [class.dragover]="arrastrandoSobre"
            (dragover)="$event.preventDefault(); arrastrandoSobre = true"
            (dragleave)="arrastrandoSobre = false"
            (drop)="alSoltar($event)"
            role="region"
            aria-label="Zona de arrastre para archivo JSON">
            <mat-icon class="drop-icon">cloud_upload</mat-icon>
            <p>Arrastre el archivo .json aquí</p>
            <p class="o-text">o</p>
            <button mat-stroked-button color="primary" type="button" (click)="fileInput.click()" aria-label="Seleccionar archivo JSON">
              Seleccionar archivo
            </button>
            <input #fileInput type="file" accept=".json" hidden (change)="alSeleccionar($event)">
          </div>

          @if (archivoSeleccionado) {
            <p class="archivo-nombre">
              <mat-icon>description</mat-icon> {{ archivoSeleccionado.name }}
              ({{ (archivoSeleccionado.size / 1024).toFixed(1) }} KB)
            </p>
          }
          @if (cargando) {
            <mat-progress-bar mode="indeterminate"></mat-progress-bar>
          }
          @if (errores.length) {
            <div class="errores" role="alert">
              <mat-icon>error</mat-icon>
              <ul>
                @for (e of errores; track e) {
                  <li>{{ e }}</li>
                }
              </ul>
            </div>
          }
        </mat-card-content>
        <mat-card-actions>
          <button mat-raised-button color="primary" [disabled]="!archivoSeleccionado || cargando" (click)="procesar()" aria-label="Procesar JSON">
            <mat-icon>play_arrow</mat-icon> Procesar
          </button>
          <button mat-button routerLink="/login" aria-label="Cerrar sesión">Cerrar sesión</button>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
  styles: [`
    .upload-container { display:flex; justify-content:center; align-items:center; min-height:100vh; background:#f5f5f5; padding:16px; }
    .upload-card { width:480px; }
    .drop-zone { border:2px dashed #90caf9; border-radius:8px; padding:32px; text-align:center; transition:background 0.2s; cursor:pointer; }
    .drop-zone.dragover { background:#e3f2fd; }
    .drop-icon { font-size:48px; width:48px; height:48px; color:#1565c0; }
    .o-text { margin:8px 0; color:#666; }
    .archivo-nombre { display:flex; align-items:center; gap:8px; margin-top:12px; }
    .errores { color:#d32f2f; margin-top:12px; display:flex; gap:8px; }
    .errores ul { margin:0; padding-left:16px; }
  `]
})
export class UploadComponent {
  archivoSeleccionado: File | null = null;
  arrastrandoSobre = false;
  cargando = false;
  errores: string[] = [];

  constructor(private conciliacion: ConciliacionService, private router: Router) {}

  alSeleccionar(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) this.establecerArchivo(input.files[0]);
  }

  alSoltar(event: DragEvent): void {
    event.preventDefault();
    this.arrastrandoSobre = false;
    const file = event.dataTransfer?.files[0];
    if (file) this.establecerArchivo(file);
  }

  private establecerArchivo(file: File): void {
    if (!file.name.endsWith('.json')) {
      this.errores = ['Solo se aceptan archivos .json'];
      return;
    }
    this.errores = [];
    this.archivoSeleccionado = file;
  }

  procesar(): void {
    if (!this.archivoSeleccionado) return;
    this.cargando = true;
    this.errores = [];
    this.conciliacion.cargarJson(this.archivoSeleccionado).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => {
        this.cargando = false;
        const api = err?.error;
        if (api?.detalles) this.errores = api.detalles;
        else this.errores = [api?.error ?? 'Error al procesar el archivo.'];
      }
    });
  }
}
