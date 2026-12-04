
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';

import {
  AuthenticationService,
  UtilizadorAdmin
} from '../../../services/authentication.service';

@Component({
  selector: 'app-utilizadores-bloqueados',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './utilizadores-bloqueados.html',
  styleUrl: './utilizadores-bloqueados.scss'
})
export class UtilizadoresBloqueados implements OnInit {

  utilizadores: UtilizadorAdmin[] = [];
  carregando = true;
  erro = '';
  sucesso = '';

  utilizadoresEmDesbloqueio = new Set<number>();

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

    this.carregarUtilizadores();
  }

  carregarUtilizadores(): void {
    this.carregando = true;
    this.erro = '';

    this.authenticationService.listarUtilizadores().subscribe({
      next: (dados) => {
        this.utilizadores = dados.filter(u => u.bloqueado);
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

        if (erro.status === 403) {
          this.erro = 'Não tens autorização para consultar os utilizadores. É necessária uma conta de administrador.';
        } else {
          this.erro = 'Não foi possível carregar os utilizadores bloqueados.';
        }

        this.cdr.markForCheck();
      }
    });
  }

  desbloquearUtilizador(utilizador: UtilizadorAdmin): void {
    if (this.utilizadoresEmDesbloqueio.has(utilizador.id)) {
      return;
    }

    const confirmar = window.confirm(
      `Tens a certeza de que pretendes desbloquear a conta de "${utilizador.nome}"?`
    );

    if (!confirmar) {
      return;
    }

    this.erro = '';
    this.sucesso = '';

    this.utilizadoresEmDesbloqueio = new Set([
      ...this.utilizadoresEmDesbloqueio,
      utilizador.id
    ]);

    this.authenticationService.desbloquearUtilizador(utilizador.id).subscribe({
      next: () => {
        this.utilizadores = this.utilizadores.filter(
          u => u.id !== utilizador.id
        );

        this.sucesso = `A conta de ${utilizador.nome} foi desbloqueada com sucesso.`;
        this.finalizarDesbloqueio(utilizador.id);
      },
      error: (erro: HttpErrorResponse) => {
        if (erro.status === 401) {
          this.finalizarDesbloqueio(utilizador.id);
          this.authenticationService.logout();
          this.router.navigate(['/login']);
          return;
        }

        if (erro.status === 403) {
          this.erro = 'Não tens autorização para desbloquear utilizadores.';
        } else if (erro.status === 404) {
          this.erro = 'Este utilizador já não existe.';
          this.carregarUtilizadores();
        } else {
          this.erro = 'Não foi possível desbloquear este utilizador.';
        }

        this.finalizarDesbloqueio(utilizador.id);
      }
    });
  }

  private finalizarDesbloqueio(id: number): void {
    const atualizados = new Set(this.utilizadoresEmDesbloqueio);
    atualizados.delete(id);
    this.utilizadoresEmDesbloqueio = atualizados;
    this.cdr.markForCheck();
  }
}
