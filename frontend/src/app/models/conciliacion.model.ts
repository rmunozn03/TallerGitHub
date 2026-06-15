export interface ConciliacionJson {
  metadata: MetadataInfo;
  ejecucion: EjecucionInfo;
  contexto: ContextoInfo;
  cuentas: Cuenta[];
  controlTotales: ControlTotales;
  incidentes: Incidente[];
}

export interface MetadataInfo {
  versionEstructura: string;
  sistemaOrigen: string;
  proceso: string;
  ambiente: string;
  charset: string;
}

export interface EjecucionInfo {
  idEjecucion: string;
  fechaProceso: string;
  fechaHoraInicio: string;
  fechaHoraFin: string;
  usuario: string;
  programa: string;
  libreria: string;
  estadoEjecucion: string;
}

export interface ContextoInfo {
  banco: string;
  sucursal: string;
  moneda: string;
  periodo: PeriodoInfo;
  rangoCuentas: RangoCuentas;
}

export interface PeriodoInfo {
  anio: number;
  mes: number;
  fechaCorte: string;
}

export interface RangoCuentas {
  desde: string;
  hasta: string;
}

export interface Cuenta {
  cuentaMayor: CuentaMayor;
  saldos: Saldos;
  resumenMovimientos: ResumenMovimientos;
  partidasConciliatorias: PartidaConciliatoria[];
  diferencias: Diferencias;
  estadoConciliacion: EstadoConciliacion;
  trazabilidad: Trazabilidad;
}

export interface CuentaMayor {
  codigoBanco: string;
  codigoSucursal: string;
  codigoMoneda: string;
  cuentaContable: string;
  descripcionCuenta: string;
  naturaleza: string;
  nivelCuenta: number;
  centroCosto: string;
}

export interface Saldos {
  saldoInicial: number;
  debitosPeriodo: number;
  creditosPeriodo: number;
  saldoFinalCalculado: number;
  saldoFinalFuente: number;
  saldoFinalConciliado: number;
}

export interface ResumenMovimientos {
  cantidadMovimientos: number;
  primerMovimiento: string;
  ultimoMovimiento: string;
}

export interface PartidaConciliatoria {
  idPartida: string;
  tipo: string;
  subtipo: string;
  referencia: string;
  fechaPartida: string;
  monto: number;
  signo: string;
  estado: string;
  origen: string;
  observacion: string;
}

export interface Diferencias {
  diferenciaNeta: number;
  diferenciaAbsoluta: number;
  toleranciaPermitida: number;
  excedeTolerancia: boolean;
  motivoPrincipal: string;
}

export interface EstadoConciliacion {
  codigo: string;
  descripcion: string;
  severidad: string;
  requiereRevision: boolean;
}

export interface Trazabilidad {
  hashCuenta: string;
  registrosFuente: RegistrosFuente;
}

export interface RegistrosFuente {
  glbln: number;
  trans: number;
  trdsc: number;
  ttran: number;
}

export interface ControlTotales {
  totalCuentasProcesadas: number;
  totalCuentasConciliadas: number;
  totalCuentasConDiferencia: number;
  sumatoriaSaldoFinalFuente: number;
  sumatoriaSaldoFinalConciliado: number;
  sumatoriaDiferenciaNeta: number;
}

export interface Incidente {
  codigo: string;
  tipo: string;
  cuentaContable: string;
  mensaje: string;
  severidad: string;
}

// DTOs de API
export interface DashboardDto {
  ejecucion: EjecucionDto;
  kpis: KpiDto;
}

export interface EjecucionDto {
  idEjecucion: string;
  fechaProceso: string;
  fechaHoraInicio: string;
  fechaHoraFin: string;
  ambiente: string;
  estadoEjecucion: string;
  usuario: string;
  programa: string;
}

export interface KpiDto {
  totalCuentasProcesadas: number;
  totalCuentasConciliadas: number;
  totalCuentasConDiferencia: number;
  sumatoriaSaldoFinalFuente: number;
  sumatoriaSaldoFinalConciliado: number;
  sumatoriaDiferenciaNeta: number;
}

export interface CuentaResumenDto {
  cuentaContable: string;
  descripcionCuenta: string;
  codigoBanco: string;
  codigoSucursal: string;
  codigoMoneda: string;
  saldoFinalFuente: number;
  saldoFinalConciliado: number;
  diferenciaNeta: number;
  toleranciaPermitida: number;
  excedeTolerancia: boolean;
  estadoCodigo: string;
  estadoDescripcion: string;
  severidad: string;
  requiereRevision: boolean;
}

export interface PagedResult<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface FiltrosCuentas {
  banco?: string;
  sucursal?: string;
  moneda?: string;
  estado?: string;
  severidad?: string;
  cuenta?: string;
  page?: number;
  pageSize?: number;
}
