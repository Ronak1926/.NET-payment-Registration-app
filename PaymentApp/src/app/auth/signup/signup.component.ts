import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../shared/auth.service';

@Component({
  selector: 'app-signup',
  standalone: false,
  templateUrl: './signup.component.html',
  styles: []
})
export class SignupComponent {
  name = '';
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
    this.auth.signup(this.name, this.email, this.password).subscribe({
      next: () => {
        this.isLoading = false;
        this.router.navigate(['/']);
      },
      error: (err: any) => {
        this.isLoading = false;
        const msg = err?.error || 'Signup failed';
        this.serverError = msg;
      }
    });
  }
}
