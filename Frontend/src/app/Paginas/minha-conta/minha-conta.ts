
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import {
  AuthenticationService,
  Perfil,
  PerfilAtualizado,
  MensagemResposta
} from '../../services/authentication.service';

@Component({
  selector: 'app-minha-conta',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './minha-conta.html',
  styleUrl: './minha-conta.scss'
})
export class MinhaConta implements OnInit {

  perfil: Perfil | null = null;
  carregando = true;
  erro = '';

  nome = '';
  email = '';
  erroPerfil = '';
  sucessoPerfil = '';
  guardarPerfilCarregando = false;

  passwordAtual = '';
  novaPassword = '';
  confirmarPassword = '';
  erroPassword = '';
  sucessoPassword = '';
  alterarPasswordCarregando = false;

  constructor(
    private authenticationService: AuthenticationService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    if (!this.authenticationService.obterToken()) {
      this.router.navigate(['/login']);
      return;
    }

    this.authenticationService.obterPerfil().subscribe({
      next: (dados: Perfil) => {
        this.perfil = dados;
        this.nome = dados.nome;
        this.email = dados.email;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: (erro: HttpErrorResponse) => {
        this.carregando = false;

        if (erro.status === 401) {
          this.authenticationService.logout();
          this.router.navigate(['/login']);
          return;
        }

        this.erro = 'Não foi possível carregar os dados da conta.';
        this.cdr.markForCheck();
      }
    });
  }

  guardarPerfil(): void {
    this.erroPerfil = '';
    this.sucessoPerfil = '';

    this.nome = this.nome.trim();
    this.email = this.email.trim();

    if (this.nome.length < 2) {
      this.erroPerfil = 'O nome deve ter pelo menos 2 caracteres.';
      return;
    }

    const formatoEmail = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!formatoEmail.test(this.email)) {
      this.erroPerfil = 'Introduz um endereço de email válido.';
      return;
    }

    if (this.guardarPerfilCarregando) {
      return;
    }

    this.guardarPerfilCarregando = true;

    this.authenticationService.atualizarPerfil(
      this.nome,
      this.email
    ).subscribe({
      next: (dados: PerfilAtualizado) => {
        if (this.perfil) {
          this.perfil = {
            ...this.perfil,
            nome: dados.nome,
            email: dados.email
          };
        }

        this.nome = dados.nome;
        this.email = dados.email;
        this.sucessoPerfil = 'Dados atualizados com sucesso.';
        this.guardarPerfilCarregando = false;
        this.cdr.markForCheck();
      },
      error: (erro: HttpErrorResponse) => {
        this.erroPerfil = erro.error?.mensagem ||
          'Não foi possível atualizar os dados.';
        this.guardarPerfilCarregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  alterarPassword(): void {
    this.erroPassword = '';
    this.sucessoPassword = '';

    if (!this.passwordAtual || !this.novaPassword || !this.confirmarPassword) {
      this.erroPassword = 'Preenche todos os campos.';
      return;
    }

    if (this.novaPassword.length < 8) {
      this.erroPassword = 'A nova palavra-passe deve ter pelo menos 8 caracteres.';
      return;
    }

    if (this.novaPassword !== this.confirmarPassword) {
      this.erroPassword = 'As novas palavras-passe não coincidem.';
      return;
    }

    if (this.alterarPasswordCarregando) {
      return;
    }

    this.alterarPasswordCarregando = true;

    this.authenticationService.alterarPassword(
      this.passwordAtual,
      this.novaPassword
    ).subscribe({
      next: (dados: MensagemResposta) => {
        this.sucessoPassword = dados.mensagem;
        this.passwordAtual = '';
        this.novaPassword = '';
        this.confirmarPassword = '';
        this.alterarPasswordCarregando = false;
        this.cdr.markForCheck();
      },
      error: (erro: HttpErrorResponse) => {
        this.erroPassword = erro.error?.mensagem ||
          'Não foi possível alterar a palavra-passe.';
        this.alterarPasswordCarregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  terminarSessao(): void {
    this.authenticationService.logout();
    this.router.navigate(['/']);
  }
}
