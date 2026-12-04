
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { Favorito, FavoritoService } from '../../services/favorito.service';
import { AuthenticationService } from '../../services/authentication.service';

@Component({
  selector: 'app-favoritos',
  standalone: true,
  imports: [RouterLink, CommonModule],
  templateUrl: './favoritos.html',
  styleUrl: './favoritos.scss'
})
export class Favoritos implements OnInit {

  favoritos: Favorito[] = [];
  carregando = true;
  erro = '';
  favoritosEmAtualizacao = new Set<number>();

  constructor(
    private favoritoService: FavoritoService,
    private authenticationService: AuthenticationService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    if (!this.authenticationService.obterToken()) {
      this.router.navigate(['/login']);
      return;
    }

    this.carregarFavoritos();
  }

  carregarFavoritos(): void {
    this.carregando = true;
    this.erro = '';

    this.favoritoService.listarFavoritos().subscribe({
      next: (dados: Favorito[]) => {
        this.favoritos = dados;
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

        this.erro = 'Não foi possível carregar os favoritos.';
        this.cdr.markForCheck();
      }
    });
  }

  removerFavorito(receitaId: number): void {
    if (this.favoritosEmAtualizacao.has(receitaId)) {
      return;
    }

    this.favoritosEmAtualizacao = new Set([
      ...this.favoritosEmAtualizacao,
      receitaId
    ]);

    this.favoritoService.removerFavorito(receitaId).subscribe({
      next: () => {
        this.favoritos = this.favoritos.filter(
          favorito => favorito.receitaId !== receitaId
        );

        this.finalizarRemocao(receitaId);
      },
      error: (erro: HttpErrorResponse) => {
        if (erro.status === 401) {
          this.authenticationService.logout();
          this.router.navigate(['/login']);
          return;
        }

        this.erro = erro.error?.mensagem ||
          'Não foi possível remover a receita dos favoritos.';

        this.finalizarRemocao(receitaId);
      }
    });
  }

  private finalizarRemocao(receitaId: number): void {
    const atualizados = new Set(this.favoritosEmAtualizacao);
    atualizados.delete(receitaId);
    this.favoritosEmAtualizacao = atualizados;
    this.cdr.markForCheck();
  }
}
