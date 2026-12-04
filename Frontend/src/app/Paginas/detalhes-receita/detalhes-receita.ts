
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import {
  Receita,
  ReceitaService,
  Comentario,
  Avaliacao
} from '../../services/receita.service';
import { AuthenticationService } from '../../services/authentication.service';

@Component({
  selector: 'app-detalhes-receita',
  standalone: true,
  imports: [RouterLink, FormsModule, DatePipe],
  templateUrl: './detalhes-receita.html',
  styleUrl: './detalhes-receita.scss'
})
export class DetalhesReceita implements OnInit {

  receita: Receita | null = null;
  comentarios: Comentario[] = [];
  avaliacoes: Avaliacao[] = [];

  carregando = true;
  carregandoComentarios = false;
  carregandoAvaliacoes = false;

  erro = '';
  erroComentario = '';
  erroAvaliacao = '';

  sucessoComentario = '';
  sucessoAvaliacao = '';

  textoComentario = '';
  classificacaoSelecionada = 0;

  enviandoComentario = false;
  enviandoAvaliacao = false;

  estaAutenticado = false;
  estaAdministrador = false;

  comentarioMenuAbertoId: number | null = null;
  mensagemModeracao = '';
  erroModeracao = '';
  moderacaoEmCurso = false;

  constructor(
    private route: ActivatedRoute,
    private receitaService: ReceitaService,
    private authenticationService: AuthenticationService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.estaAutenticado = !!this.authenticationService.obterToken();

    this.estaAdministrador =
      this.authenticationService.obterUtilizador()?.tipo === 'Administrador';

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id || id <= 0) {
      this.erro = 'Receita não encontrada.';
      this.carregando = false;
      return;
    }

    this.receitaService.obterReceita(id).subscribe({
      next: (dados) => {
        this.receita = dados;
        this.carregando = false;
        this.carregarComentarios(id);
        this.carregarAvaliacoes(id);
        this.cdr.markForCheck();
      },
      error: () => {
        this.erro = 'Não foi possível encontrar a receita.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  get mediaAvaliacoes(): number {
    if (this.avaliacoes.length === 0) {
      return 0;
    }

    const total = this.avaliacoes.reduce(
      (soma, avaliacao) => soma + avaliacao.classificacao,
      0
    );

    return total / this.avaliacoes.length;
  }

  get mediaFormatada(): string {
    return this.mediaAvaliacoes.toFixed(1);
  }

  carregarComentarios(id: number): void {
    this.carregandoComentarios = true;

    this.receitaService.listarComentarios(id).subscribe({
      next: (dados) => {
        this.comentarios = dados;
        this.carregandoComentarios = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.carregandoComentarios = false;
        this.erroComentario = 'Não foi possível carregar os comentários.';
        this.cdr.markForCheck();
      }
    });
  }

  carregarAvaliacoes(id: number): void {
    this.carregandoAvaliacoes = true;

    this.receitaService.listarAvaliacoes(id).subscribe({
      next: (dados) => {
        this.avaliacoes = dados;
        this.carregandoAvaliacoes = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.carregandoAvaliacoes = false;
        this.erroAvaliacao = 'Não foi possível carregar as avaliações.';
        this.cdr.markForCheck();
      }
    });
  }

  selecionarClassificacao(estrela: number): void {
    this.classificacaoSelecionada = estrela;
  }

  publicarComentario(): void {
    if (!this.receita || !this.textoComentario.trim() || this.enviandoComentario) {
      return;
    }

    if (!this.estaAutenticado) {
      this.erroComentario = 'Inicia sessão para comentar.';
      return;
    }

    const texto = this.textoComentario.trim();
    const receitaId = this.receita.id;

    this.enviandoComentario = true;
    this.erroComentario = '';
    this.sucessoComentario = '';

    this.receitaService.criarComentario(receitaId, texto).subscribe({
      next: () => {
        this.textoComentario = '';
        this.enviandoComentario = false;
        this.sucessoComentario = 'Comentário publicado com sucesso!';
        this.carregarComentarios(receitaId);
        this.cdr.detectChanges();
      },
      error: (erro: HttpErrorResponse) => {
        this.enviandoComentario = false;
        this.erroComentario = erro.error?.mensagem ||
          (erro.status === 401
            ? 'A tua sessão terminou. Inicia sessão novamente.'
            : 'Não foi possível publicar o comentário.');
        this.cdr.detectChanges();
      }
    });
  }

  publicarAvaliacao(): void {
    if (!this.receita || this.classificacaoSelecionada < 1 || this.enviandoAvaliacao) {
      return;
    }

    if (!this.estaAutenticado) {
      this.erroAvaliacao = 'Inicia sessão para avaliar.';
      return;
    }

    this.enviandoAvaliacao = true;
    this.erroAvaliacao = '';
    this.sucessoAvaliacao = '';

    this.receitaService.criarAvaliacao(
      this.receita.id,
      this.classificacaoSelecionada
    ).subscribe({
      next: () => {
        this.enviandoAvaliacao = false;
        this.sucessoAvaliacao = 'Avaliação enviada com sucesso!';
        this.carregarAvaliacoes(this.receita!.id);
        this.cdr.markForCheck();
      },
      error: (erro: HttpErrorResponse) => {
        this.enviandoAvaliacao = false;
        this.erroAvaliacao = erro.error?.mensagem ||
          (erro.status === 401
            ? 'A tua sessão terminou. Inicia sessão novamente.'
            : erro.status === 409
              ? 'Já enviaste uma avaliação para esta receita.'
              : 'Não foi possível enviar a avaliação.');
        this.cdr.markForCheck();
      }
    });
  }

  alternarMenuComentario(id: number): void {
    if (this.moderacaoEmCurso) {
      return;
    }

    this.comentarioMenuAbertoId =
      this.comentarioMenuAbertoId === id ? null : id;

    this.erroModeracao = '';
    this.mensagemModeracao = '';
  }

  eliminarComentario(comentario: Comentario): void {
    if (!this.estaAdministrador || this.moderacaoEmCurso) {
      return;
    }

    const confirmar = window.confirm(
      'Tens a certeza de que pretendes eliminar este comentário?'
    );

    if (!confirmar) {
      return;
    }

    this.moderacaoEmCurso = true;
    this.erroModeracao = '';
    this.mensagemModeracao = '';

    this.receitaService.eliminarComentario(comentario.id).subscribe({
      next: () => {
        this.comentarios = this.comentarios.filter(
          c => c.id !== comentario.id
        );

        this.comentarioMenuAbertoId = null;
        this.mensagemModeracao = 'Comentário eliminado com sucesso!';
        this.moderacaoEmCurso = false;
        this.cdr.detectChanges();
      },
      error: (erro: HttpErrorResponse) => {
        this.erroModeracao =
          erro.error?.mensagem || 'Não foi possível eliminar o comentário.';
        this.moderacaoEmCurso = false;
        this.cdr.detectChanges();
      }
    });
  }

  bloquearAutorComentario(comentario: Comentario): void {
    if (
      !this.estaAdministrador ||
      !comentario.utilizador?.id ||
      this.moderacaoEmCurso
    ) {
      return;
    }

    const nome = comentario.utilizador.nome;
    const confirmar = window.confirm(
      `Tens a certeza de que pretendes bloquear ${nome}?`
    );

    if (!confirmar) {
      return;
    }

    this.moderacaoEmCurso = true;
    this.erroModeracao = '';
    this.mensagemModeracao = '';

    this.authenticationService
      .bloquearUtilizador(comentario.utilizador.id)
      .subscribe({
        next: () => {
          this.comentarioMenuAbertoId = null;
          this.mensagemModeracao =
            `O utilizador ${nome} foi bloqueado com sucesso!`;
          this.moderacaoEmCurso = false;
          this.cdr.detectChanges();
        },
        error: (erro: HttpErrorResponse) => {
          this.erroModeracao =
            erro.error?.mensagem || 'Não foi possível bloquear o utilizador.';
          this.moderacaoEmCurso = false;
          this.cdr.detectChanges();
        }
      });
  }
}
