import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatChipsModule } from '@angular/material/chips';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Chart, ChartConfiguration } from 'chart.js/auto';
import { ConciliacionService } from '../../core/conciliacion.service';
import { DashboardStore } from '../../core/dashboard.store';
import { AuthService } from '../../core/auth.service';
import { ExportService } from '../../shared/export.service';
import { DashboardDto, CuentaResumenDto, PagedResult, FiltrosCuentas } from '../../models/conciliacion.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatToolbarModule, MatCardModule, MatFormFieldModule, MatSelectModule,
    MatInputModule, MatButtonModule, MatIconModule, MatTableModule,
    MatPaginatorModule, MatChipsModule, MatTabsModule, MatTooltipModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit, AfterViewInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();

  @ViewChild('pieCanvas') pieCanvasRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('barCanvas') barCanvasRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('compareCanvas') compareCanvasRef!: ElementRef<HTMLCanvasElement>;

  private pieChart: Chart | null = null;
  private barChart: Chart | null = null;
  private compareChart: Chart | null = null;

  dashboard: DashboardDto | null = null;
  cuentas: CuentaResumenDto[] = [];
  totalCuentas = 0;
  paginaActual = 1;
  tamanioPagina = 20;
  cargando = false;
  cuentaSeleccionada: any = null;
  graficasListas = false;

  filtros: FiltrosCuentas = {};
  estadosFiltro = ['CONCILIADA', 'PARCIAL', 'NO_CONCILIADA'];
  severidadesFiltro = ['BAJA', 'MEDIA', 'ALTA', 'CRITICA'];

  columnaTabla = ['cuentaContable', 'descripcionCuenta', 'saldoFinalFuente', 'saldoFinalConciliado',
                  'diferenciaNeta', 'estadoCodigo', 'severidad', 'acciones'];

  constructor(
    private conciliacionSvc: ConciliacionService,
    public store: DashboardStore,
    public auth: AuthService,
    private exportSvc: ExportService
  ) {}

  ngOnInit(): void {
    this.cargarDashboard();
    this.store.filtros$.pipe(takeUntil(this.destroy$)).subscribe(f => {
      this.filtros = { ...f };
      this.cargarCuentas(f);
    });
  }

  ngAfterViewInit(): void {
    this.graficasListas = true;
  }

  ngOnDestroy(): void {
    this.pieChart?.destroy();
    this.barChart?.destroy();
    this.compareChart?.destroy();
    this.destroy$.next();
    this.destroy$.complete();
  }

  private cargarDashboard(): void {
    this.conciliacionSvc.obtenerDashboard().subscribe({
      next: d => { this.dashboard = d; },
      error: () => {}
    });
  }

  private cargarCuentas(filtros: FiltrosCuentas): void {
    this.cargando = true;
    this.conciliacionSvc.obtenerCuentas(filtros).subscribe({
      next: (res: PagedResult<CuentaResumenDto>) => {
        this.cuentas = res.items;
        this.totalCuentas = res.total;
        this.cargando = false;
        if (this.graficasListas) {
          setTimeout(() => this.actualizarGraficas(res.items), 0);
        }
      },
      error: () => { this.cargando = false; }
    });
  }

  private actualizarGraficas(cuentas: CuentaResumenDto[]): void {
    // Pie: distribución de estados
    const conteo: Record<string, number> = {};
    cuentas.forEach(c => { conteo[c.estadoCodigo] = (conteo[c.estadoCodigo] ?? 0) + 1; });
    const coloresPie: Record<string, string> = {
      CONCILIADA: '#4caf50', PARCIAL: '#ff9800', NO_CONCILIADA: '#f44336'
    };

    this.pieChart?.destroy();
    if (this.pieCanvasRef?.nativeElement) {
      this.pieChart = new Chart(this.pieCanvasRef.nativeElement, {
        type: 'pie',
        data: {
          labels: Object.keys(conteo),
          datasets: [{ data: Object.values(conteo), backgroundColor: Object.keys(conteo).map(k => coloresPie[k] ?? '#9e9e9e') }]
        },
        options: { responsive: true, plugins: { legend: { position: 'bottom' } } }
      });
    }

    // Bar: top 10 diferencias
    const top10 = [...cuentas].sort((a, b) => Math.abs(b.diferenciaNeta) - Math.abs(a.diferenciaNeta)).slice(0, 10);
    this.barChart?.destroy();
    if (this.barCanvasRef?.nativeElement) {
      this.barChart = new Chart(this.barCanvasRef.nativeElement, {
        type: 'bar',
        data: {
          labels: top10.map(c => c.cuentaContable),
          datasets: [{ label: 'Diferencia Absoluta', data: top10.map(c => Math.abs(c.diferenciaNeta)), backgroundColor: '#1565c0' }]
        },
        options: { indexAxis: 'y', responsive: true, plugins: { legend: { display: false } } }
      } as ChartConfiguration);
    }

    // Bar comparativo: fuente vs conciliado (top 5)
    const top5 = top10.slice(0, 5);
    this.compareChart?.destroy();
    if (this.compareCanvasRef?.nativeElement) {
      this.compareChart = new Chart(this.compareCanvasRef.nativeElement, {
        type: 'bar',
        data: {
          labels: top5.map(c => c.cuentaContable),
          datasets: [
            { label: 'Saldo Fuente', data: top5.map(c => c.saldoFinalFuente), backgroundColor: '#42a5f5' },
            { label: 'Saldo Conciliado', data: top5.map(c => c.saldoFinalConciliado), backgroundColor: '#66bb6a' }
          ]
        },
        options: { responsive: true }
      });
    }
  }

  aplicarFiltros(): void { this.store.aplicarFiltros(this.filtros); }
  limpiarFiltros(): void { this.filtros = {}; this.store.limpiarFiltros(); }

  alCambiarPagina(event: PageEvent): void {
    this.tamanioPagina = event.pageSize;
    this.store.cambiarPagina(event.pageIndex + 1);
  }

  verDetalle(cuenta: CuentaResumenDto): void {
    this.conciliacionSvc.obtenerDetalleCuenta(cuenta.cuentaContable).subscribe({
      next: d => { this.cuentaSeleccionada = d; }
    });
  }

  cerrarDetalle(): void { this.cuentaSeleccionada = null; }

  exportarCSV(): void {
    const cols = ['cuentaContable', 'descripcionCuenta', 'saldoFinalFuente', 'saldoFinalConciliado', 'diferenciaNeta', 'estadoCodigo', 'severidad'];
    this.exportSvc.exportarCSV(this.cuentas as any[], cols, 'cuentas_conciliacion');
  }

  colorEstado(codigo: string): string {
    if (codigo === 'CONCILIADA') return 'primary';
    if (codigo === 'PARCIAL') return 'accent';
    return 'warn';
  }

  colorSeveridad(sev: string): string {
    const map: Record<string, string> = { BAJA: '#1565c0', MEDIA: '#f9a825', ALTA: '#e65100', CRITICA: '#b71c1c' };
    return map[sev] ?? '#757575';
  }
}
