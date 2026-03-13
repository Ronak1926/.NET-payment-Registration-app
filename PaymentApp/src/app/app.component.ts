import { Component, OnInit } from '@angular/core';
import { AuthService } from './shared/auth.service';

@Component({
  selector: 'app-root',
  standalone: false,
  templateUrl: './app.component.html',
  styles: []
})
export class AppComponent implements OnInit {
  title = 'PaymentApp';

  isDark = false;

  constructor(public auth: AuthService) {}

  ngOnInit(): void {
    const saved = localStorage.getItem('theme');
    if (saved === 'dark' || saved === 'light') {
      this.setTheme(saved);
      return;
    }

    const prefersDark = window.matchMedia?.('(prefers-color-scheme: dark)')?.matches;
    this.setTheme(prefersDark ? 'dark' : 'light');
  }

  toggleTheme(): void {
    this.setTheme(this.isDark ? 'light' : 'dark');
  }

  logout(): void {
    this.auth.logout();
  }

  private setTheme(theme: 'light' | 'dark'): void {
    this.isDark = theme === 'dark';
    document.documentElement.classList.toggle('dark', this.isDark);
    localStorage.setItem('theme', theme);
  }
}
