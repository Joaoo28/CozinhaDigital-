
import { Component, ChangeDetectorRef, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthenticationService } from '../../services/authentication.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {

  private authenticationService = inject(AuthenticationService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  email = '';
  password = '';
  erro = '';
  carregando = false;

  entrar(): void {
    this.erro = '';

    this.email = this.email.trim();

    const formatoEmail = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!this.email) {
      this.erro = 'O email é obrigatório.';
      return;
    }

    if (!formatoEmail.test(this.email)) {
      this.erro = 'Introduz um endereço de email válido.';
      return;
    }

    if (!this.password) {
      this.erro = 'A palavra-passe é obrigatória.';
      return;
    }

    if (this.carregando) {
      return;
    }

    this.carregando = true;

    this.authenticationService.login(this.email, this.password)
      .subscribe({
        next: () => {
          this.carregando = false;
          this.router.navigate(['/']);
          this.cdr.markForCheck();
        },
        error: (erro) => {
          this.erro = erro.error?.mensagem ||
            'Não foi possível iniciar sessão.';
          this.carregando = false;
          this.cdr.markForCheck();
        }
      });
  }
}
