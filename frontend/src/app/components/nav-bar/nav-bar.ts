import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { TranslocoModule, TranslocoService } from '@jsverse/transloco';
import { Theme } from '../../services/theme';
import { Auth } from '../../services/auth';
import { MatDividerModule } from '@angular/material/divider';

@Component({
  selector: 'app-nav-bar',
  imports: [RouterLink, MatToolbarModule, MatButtonModule, MatIconModule, MatMenuModule, MatDividerModule, TranslocoModule],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.scss',
})
export class NavBar {
  theme = inject(Theme);
  auth = inject(Auth);
  private transloco = inject(TranslocoService);
  private router = inject(Router);

  get currentLang(): string {
    return this.transloco.getActiveLang().toUpperCase();
  }

  toggleLanguage(): void {
    const next = this.transloco.getActiveLang() === 'es' ? 'en' : 'es';
    this.auth.setLanguage(next);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/']);
  }
}