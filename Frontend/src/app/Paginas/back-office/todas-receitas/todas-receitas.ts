import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';

import { Receita, ReceitaService } from '../../../services/receita.service';
import { AuthenticationService } from '../../../services/authentication.service';

@Component({
  selector: 'app-todas-receitas',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './todas-receitas.html',
  styleUrl: './todas-receitas.scss'
})
export class TodasReceitas implements OnInit {

  receitas: Receita[] = [];
  carregando = true;
  erro = '';
  sucesso = '';

  receitasEmEliminacao = new Set<number>();

  constructor(
    private receitaService: ReceitaService,
    private authenticationService: AuthenticationService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    if (!this.authenticationService.obterToken()) {
      this.router.navigate(['/login']);
      return;
    }

    const utilizador = this.authenticationService.obterUtilizador();

    if (utilizador?.tipo !== 'Administrador') {
      this.router.navigate(['/']);
      return;
    }

    this.carregarReceitas();
  }

  carregarReceitas(): void {
    this.carregando = true;
    this.erro = '';

    this.receitaService.listarReceitas().subscribe({
      next: (dados) => {
        this.receitas = dados;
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
          this.erro = 'Não tens autorização para consultar todas as receitas.';
        } else {
          this.erro = 'Não foi possível carregar as receitas.';
        }

        this.cdr.markForCheck();
      }
    });
  }

  eliminarReceita(receita: Receita): void {
    if (this.receitasEmEliminacao.has(receita.id)) {
      return;
    }

    const confirmar = window.confirm(
      `Tens a certeza de que pretendes eliminar "${receita.nome}"? Esta ação não pode ser desfeita.`
    );

    if (!confirmar) {
      return;
    }

    this.erro = '';
    this.sucesso = '';

    this.receitasEmEliminacao = new Set([
      ...this.receitasEmEliminacao,
      receita.id
    ]);

    this.receitaService.eliminarReceita(receita.id).subscribe({
      next: () => {
        this.receitas = this.receitas.filter(r => r.id !== receita.id);
        this.sucesso = `A receita "${receita.nome}" foi eliminada com sucesso.`;
        this.finalizarEliminacao(receita.id);
      },
      error: (erro: HttpErrorResponse) => {
        if (erro.status === 401) {
          this.finalizarEliminacao(receita.id);
          this.authenticationService.logout();
          this.router.navigate(['/login']);
          return;
        }

        if (erro.status === 403) {
          this.erro = 'Não tens autorização para eliminar receitas.';
        } else if (erro.status === 404) {
          this.erro = 'A receita já não existe.';
          this.carregarReceitas();
        } else {
          this.erro = 'Não foi possível eliminar a receita.';
        }

        this.finalizarEliminacao(receita.id);
      }
    });
  }

  private finalizarEliminacao(id: number): void {
    const atualizados = new Set(this.receitasEmEliminacao);
    atualizados.delete(id);
    this.receitasEmEliminacao = atualizados;
    this.cdr.markForCheck();
  }
}