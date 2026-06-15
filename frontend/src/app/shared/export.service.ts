import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ExportService {
  exportarCSV(datos: Record<string, unknown>[], columnas: string[], nombreArchivo: string): void {
    const header = columnas.join(',');
    const filas = datos.map(d =>
      columnas.map(c => {
        const val = d[c];
        const str = val === null || val === undefined ? '' : String(val);
        return str.includes(',') ? `"${str}"` : str;
      }).join(',')
    );
    const csv = [header, ...filas].join('\n');
    this.descargar(new Blob(['﻿' + csv], { type: 'text/csv;charset=utf-8' }), `${nombreArchivo}.csv`);
  }

  exportarJSON(datos: unknown, nombreArchivo: string): void {
    const json = JSON.stringify(datos, null, 2);
    this.descargar(new Blob([json], { type: 'application/json' }), `${nombreArchivo}.json`);
  }

  private descargar(blob: Blob, nombre: string): void {
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = nombre;
    a.click();
    URL.revokeObjectURL(url);
  }
}
