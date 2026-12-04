
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { Observable, map } from 'rxjs';

import { Receita, ReceitaService } from '../../services/receita.service';
import {
  AuthenticationService,
  LoginResposta
} from '../../services/authentication.service';
import { FavoritoService } from '../../services/favorito.service';

@Component({
  selector: 'app-inicio',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './inicio.html',
  styleUrl: './inicio.scss'
})
export class Inicio implements OnInit {

  receitas: Receita[] = [];
  utilizador: LoginResposta['utilizador'] | null = null;

  favoritosIds = new Set<number>();
  favoritosEmAtualizacao = new Set<number>();

  carregando = false;
  erro = '';
  erroFavoritos = '';

  constructor(
    private receitaService: ReceitaService,
    private authenticationService: AuthenticationService,
    private favoritoService: FavoritoService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.utilizador = this.authenticationService.obterUtilizador();
    this.carregarReceitas();

    if (this.authenticationService.obterToken()) {
      this.carregarFavoritos();
    }
  }

  carregarReceitas(): void {
    this.carregando = true;
    this.erro = '';

    this.receitaService.listarReceitas().subscribe({
      next: (dados: Receita[]) => {
        this.receitas = dados;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: (_erro: HttpErrorResponse) => {
        this.erro = 'Não foi possível carregar as receitas.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  carregarFavoritos(): void {
    this.favoritoService.listarFavoritos().subscribe({
      next: (dados) => {
        this.favoritosIds = new Set(
          dados.map(favorito => favorito.receitaId)
        );

        this.cdr.markForCheck();
      },
      error: (erro: HttpErrorResponse) => {
        if (erro.status === 401) {
          this.authenticationService.logout();
          this.utilizador = null;
        }

        this.cdr.markForCheck();
      }
    });
  }

  estaNosFavoritos(receitaId: number): boolean {
    return this.favoritosIds.has(receitaId);
  }

  alternarFavorito(receitaId: number): void {
    if (!this.authenticationService.obterToken()) {
      this.router.navigate(['/login']);
      return;
    }

    if (this.favoritosEmAtualizacao.has(receitaId)) {
      return;
    }

    this.erroFavoritos = '';

    this.favoritosEmAtualizacao = new Set([
      ...this.favoritosEmAtualizacao,
      receitaId
    ]);

    const remover = this.estaNosFavoritos(receitaId);

    const pedido: Observable<void> = remover
      ? this.favoritoService.removerFavorito(receitaId)
      : this.favoritoService.adicionarFavorito(receitaId).pipe(
          map(() => undefined)
        );

    pedido.subscribe({
      next: () => {
        const novosFavoritos = new Set(this.favoritosIds);

        if (remover) {
          novosFavoritos.delete(receitaId);
        } else {
          novosFavoritos.add(receitaId);
        }

        this.favoritosIds = novosFavoritos;
        this.finalizarAtualizacao(receitaId);
      },
      error: (erro: HttpErrorResponse) => {
        this.erroFavoritos = erro.error?.mensagem ||
          'Não foi possível atualizar os favoritos.';

        if (erro.status === 401) {
          this.authenticationService.logout();
          this.utilizador = null;
          this.router.navigate(['/login']);
        }

        this.finalizarAtualizacao(receitaId);
      }
    });
  }

  private finalizarAtualizacao(receitaId: number): void {
    const atualizados = new Set(this.favoritosEmAtualizacao);

    atualizados.delete(receitaId);

    this.favoritosEmAtualizacao = atualizados;
    this.cdr.markForCheck();
  }

  pesquisarReceitas(event: Event): void {
    const nome = (event.target as HTMLInputElement).value.trim();

    if (!nome) {
      this.carregarReceitas();
      return;
    }

    this.carregando = true;
    this.erro = '';

    this.receitaService.pesquisarReceitas(nome).subscribe({
      next: (dados: Receita[]) => {
        this.receitas = dados;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: (_erro: HttpErrorResponse) => {
        this.erro = 'Erro ao pesquisar receitas.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }
}
