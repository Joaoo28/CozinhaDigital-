
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';

import { Receita, ReceitaService } from '../../../services/receita.service';
import { AuthenticationService } from '../../../services/authentication.service';

@Component({
  selector: 'app-receitas-pendentes',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './receitas-pendentes.html',
  styleUrl: './receitas-pendentes.scss'
})
export class ReceitasPendentes implements OnInit {

  receitas: Receita[] = [];

  carregando = true;
  erro = '';
  sucesso = '';

  receitasEmValidacao = new Set<number>();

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

    this.carregarReceitas();
  }

  carregarReceitas(): void {
    this.carregando = true;
    this.erro = '';

    this.receitaService.listarReceitasPendentes().subscribe({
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
          this.erro = 'Não tens autorização para aceder ao Back Office. É necessária uma conta de administrador.';
        } else {
          this.erro = 'Não foi possível carregar as receitas.';
        }

        this.cdr.markForCheck();
      }
    });
  }

  aprovarReceita(id: number): void {
    if (this.receitasEmValidacao.has(id)) {
      return;
    }

    this.erro = '';
    this.sucesso = '';

    this.iniciarOperacao(id);

    this.receitaService.validarReceita(id).subscribe({
      next: () => {
        this.sucesso = 'Receita aprovada com sucesso!';
        this.finalizarValidacao(id);
        this.carregarReceitas();
      },
      error: (erro: HttpErrorResponse) => {
        this.tratarErroOperacao(erro, id, 'aprovar');
      }
    });
  }

  rejeitarReceita(id: number): void {
    if (this.receitasEmValidacao.has(id)) {
      return;
    }

    const confirmar = window.confirm(
      'Tens a certeza de que pretendes rejeitar esta receita? Esta ação elimina a submissão pendente.'
    );

    if (!confirmar) {
      return;
    }

    this.erro = '';
    this.sucesso = '';

    this.iniciarOperacao(id);

    this.receitaService.rejeitarReceita(id).subscribe({
      next: () => {
        this.sucesso = 'Receita rejeitada com sucesso!';
        this.finalizarValidacao(id);
        this.carregarReceitas();
      },
      error: (erro: HttpErrorResponse) => {
        this.tratarErroOperacao(erro, id, 'rejeitar');
      }
    });
  }

  private iniciarOperacao(id: number): void {
    this.receitasEmValidacao = new Set([
      ...this.receitasEmValidacao,
      id
    ]);
    this.cdr.markForCheck();
  }

  private tratarErroOperacao(
    erro: HttpErrorResponse,
    id: number,
    operacao: string
  ): void {
    this.finalizarValidacao(id);

    if (erro.status === 401) {
      this.authenticationService.logout();
      this.router.navigate(['/login']);
      return;
    }

    if (erro.status === 403) {
      this.erro = `Não tens autorização para ${operacao} receitas.`;
    } else if (erro.status === 404) {
      this.erro = 'A receita já não está pendente ou não foi encontrada.';
    } else {
      this.erro = `Não foi possível ${operacao} a receita.`;
    }

    this.cdr.markForCheck();
  }

  private finalizarValidacao(id: number): void {
    const atualizados = new Set(this.receitasEmValidacao);
    atualizados.delete(id);
    this.receitasEmValidacao = atualizados;
    this.cdr.markForCheck();
  }
}
