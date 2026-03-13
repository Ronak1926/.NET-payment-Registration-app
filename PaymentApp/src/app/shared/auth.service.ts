import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from 'src/environments/environment';
import { tap } from 'rxjs/operators';

type AuthResponse = {
  token: string;
  email: string;
  name: string;
};

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly tokenKey = 'auth_token';
  private readonly emailKey = 'auth_email';
  private readonly nameKey = 'auth_name';
  private readonly url = environment.apiBaseUrl + '/Auth';

  constructor(private http: HttpClient, private router: Router) {}

  get token(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  get email(): string | null {
    return localStorage.getItem(this.emailKey);
  }

  get isLoggedIn(): boolean {
    return !!this.token;
  }

  get name(): string | null {
    return localStorage.getItem(this.nameKey);
  }

  login(email: string, password: string) {
    return this.http
      .post<AuthResponse>(this.url + '/login', { email, password })
      .pipe(tap(res => this.setSession(res)));
  }

  signup(name: string, email: string, password: string) {
    return this.http
      .post<AuthResponse>(this.url + '/register', { name, email, password })
      .pipe(tap(res => this.setSession(res)));
  }

  logout() {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.emailKey);
    localStorage.removeItem(this.nameKey);
    this.router.navigate(['/login']);
  }

  private setSession(res: AuthResponse) {
    localStorage.setItem(this.tokenKey, res.token);
    localStorage.setItem(this.emailKey, res.email);
    localStorage.setItem(this.nameKey, res.name);
  }
}
