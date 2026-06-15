import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <div class="login-container">
      <mat-card class="login-card">
        <mat-card-header>
          <mat-card-title>Conciliación GLBLN</mat-card-title>
          <mat-card-subtitle>Sistema de Visualización Contable</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <form #loginForm="ngForm" (ngSubmit)="iniciarSesion()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Usuario</mat-label>
              <input matInput [(ngModel)]="username" name="username" required autocomplete="username" aria-label="Usuario">
              <mat-icon matSuffix>person</mat-icon>
            </mat-form-field>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Contraseña</mat-label>
              <input matInput [type]="ocultarPass ? 'password' : 'text'" [(ngModel)]="password" name="password" required autocomplete="current-password" aria-label="Contraseña">
              <button mat-icon-button matSuffix type="button" (click)="ocultarPass = !ocultarPass" [attr.aria-label]="ocultarPass ? 'Mostrar contraseña' : 'Ocultar contraseña'">
                <mat-icon>{{ ocultarPass ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
            </mat-form-field>
            @if (error) {
              <p class="error-msg" role="alert">{{ error }}</p>
            }
            <button mat-raised-button color="primary" type="submit" [disabled]="cargando" class="full-width login-btn" aria-label="Iniciar sesión">
              {{ cargando ? 'Autenticando...' : 'Iniciar Sesión' }}
            </button>
          </form>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .login-container { display:flex; justify-content:center; align-items:center; min-height:100vh; background:#f5f5f5; }
    .login-card { width:380px; padding:16px; }
    .full-width { width:100%; display:block; margin-bottom:12px; }
    .login-btn { margin-top:8px; }
    .error-msg { color:#d32f2f; font-size:0.85rem; margin-bottom:8px; }
  `]
})
export class LoginComponent {
  username = '';
  password = '';
  ocultarPass = true;
  error = '';
  cargando = false;

  constructor(private auth: AuthService, private router: Router) {}

  iniciarSesion(): void {
    this.error = '';
    this.cargando = true;
    this.auth.login(this.username, this.password).subscribe({
      next: () => this.router.navigate(['/upload']),
      error: () => {
        this.error = 'Credenciales inválidas. Intente nuevamente.';
        this.cargando = false;
      }
    });
  }
}
