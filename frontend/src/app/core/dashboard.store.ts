import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { FiltrosCuentas } from '../models/conciliacion.model';

@Injectable({ providedIn: 'root' })
export class DashboardStore {
  private readonly _filtros = new BehaviorSubject<FiltrosCuentas>({ page: 1, pageSize: 20 });
  readonly filtros$ = this._filtros.asObservable();

  aplicarFiltros(filtros: Partial<FiltrosCuentas>): void {
    this._filtros.next({ ...this._filtros.value, ...filtros, page: 1 });
  }

  cambiarPagina(page: number): void {
    this._filtros.next({ ...this._filtros.value, page });
  }

  limpiarFiltros(): void {
    this._filtros.next({ page: 1, pageSize: 20 });
  }

  getFiltrosActuales(): FiltrosCuentas {
    return this._filtros.value;
  }
}
