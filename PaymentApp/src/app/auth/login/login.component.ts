import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../shared/auth.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styles: []
})
export class LoginComponent {
  email = '';
  password = '';
  showPassword = false;
  isLoading = false;
  submitted = false;
  serverError = '';

  constructor(
    private auth: AuthService,
    private router: Router
  ) {}

  submit(form: any) {
    this.submitted = true;
    this.serverError = '';
    if (form?.invalid) {
      return;
    }
    this.isLoading = true;
    this.auth.login(this.email, this.password).subscribe({
      next: () => {
        this.isLoading = false;
        this.router.navigate(['/']);
      },
      error: () => {
        this.isLoading = false;
        this.serverError = 'Invalid email or password';
      }
    });
  }
}
