import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { DashboardDto, CuentaResumenDto, PagedResult, FiltrosCuentas } from '../models/conciliacion.model';

@Injectable({ providedIn: 'root' })
export class ConciliacionService {
  private readonly base = `${environment.apiUrl}/conciliacion`;

  constructor(private http: HttpClient) {}

  cargarJson(archivo: File): Observable<{ idEjecucion: string; mensaje: string }> {
    const formData = new FormData();
    formData.append('archivo', archivo);
    return this.http.post<{ idEjecucion: string; mensaje: string }>(`${this.base}/cargar`, formData);
  }

  obtenerDashboard(): Observable<DashboardDto> {
    return this.http.get<DashboardDto>(`${this.base}/dashboard`);
  }

  obtenerCuentas(filtros: FiltrosCuentas): Observable<PagedResult<CuentaResumenDto>> {
    let params = new HttpParams();
    if (filtros.banco) params = params.set('banco', filtros.banco);
    if (filtros.sucursal) params = params.set('sucursal', filtros.sucursal);
    if (filtros.moneda) params = params.set('moneda', filtros.moneda);
    if (filtros.estado) params = params.set('estado', filtros.estado);
    if (filtros.severidad) params = params.set('severidad', filtros.severidad);
    if (filtros.cuenta) params = params.set('cuenta', filtros.cuenta);
    if (filtros.page) params = params.set('page', filtros.page.toString());
    if (filtros.pageSize) params = params.set('pageSize', filtros.pageSize.toString());
    return this.http.get<PagedResult<CuentaResumenDto>>(`${this.base}/cuentas`, { params });
  }

  obtenerDetalleCuenta(cuentaContable: string): Observable<any> {
    return this.http.get(`${this.base}/cuentas/${cuentaContable}`);
  }

  exportar(formato: 'csv' | 'json', filtros?: Partial<FiltrosCuentas>): Observable<Blob> {
    let params = new HttpParams().set('formato', formato);
    if (filtros?.banco) params = params.set('banco', filtros.banco);
    if (filtros?.estado) params = params.set('estado', filtros.estado);
    return this.http.get(`${this.base}/exportar`, { params, responseType: 'blob' });
  }
}
