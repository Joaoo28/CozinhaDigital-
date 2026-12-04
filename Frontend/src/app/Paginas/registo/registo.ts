
import { Component, ChangeDetectorRef } from '@angular/core';
import { AuthenticationService } from '../../services/authentication.service';
import { FormsModule, NgForm } from '@angular/forms';


@Component({
  selector: 'app-registo',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './registo.html',
  styleUrl: './registo.scss'
})
export class Registo {

  nome = '';
  email = '';
  password = '';
  erro = '';
  sucesso = '';
  carregando = false;

  constructor(
    private authenticationService: AuthenticationService,
    private cdr: ChangeDetectorRef
  ) {}

  registar(form: NgForm): void {
    this.erro = '';
    this.sucesso = '';

    this.nome = this.nome.trim();
    this.email = this.email.trim();

    if (this.nome.length < 2) {
      this.erro = 'O nome deve ter pelo menos 2 caracteres.';
      return;
    }

    const formatoEmail = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!formatoEmail.test(this.email)) {
      this.erro = 'Introduz um endereço de email válido.';
      return;
    }

    if (this.password.length < 8) {
      this.erro = 'A palavra-passe deve ter pelo menos 8 caracteres.';
      return;
    }

    if (this.carregando) {
      return;
    }

    this.carregando = true;

    this.authenticationService.registar(
      this.nome,
      this.email,
      this.password
    ).subscribe({
      next: () => {
        this.sucesso = 'Conta criada com sucesso! Já podes iniciar sessão.';

        this.nome = '';
        this.email = '';
        this.password = '';

        form.resetForm({
          nome: '',
          email: '',
          password: ''
        });

        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: (erro) => {
        this.erro = erro.error?.mensagem ||
          'Não foi possível criar a conta.';

        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }
}
