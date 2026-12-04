
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import {
  ReceitaService,
  Categoria,
  Ingrediente,
  NovaReceita
} from '../../services/receita.service';

import { AuthenticationService } from '../../services/authentication.service';

interface IngredienteSelecionado {
  ingredienteId: number | null;
  quantidade: number | null;
  unidade: string;
}

@Component({
  selector: 'app-submeter-receita',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './submeter-receita.html',
  styleUrl: './submeter-receita.scss'
})
export class SubmeterReceita implements OnInit {

  nome = '';
  descricao = '';
  modoPreparacao = '';
  dificuldade = '';
  duracaoMinutos: number | null = null;
  categoriaId: number | null = null;

  imagemUrl = '';

  categorias: Categoria[] = [];
  ingredientes: Ingrediente[] = [];

  ingredientesSelecionados: IngredienteSelecionado[] = [
    {
      ingredienteId: null,
      quantidade: null,
      unidade: ''
    }
  ];

  carregandoCategorias = true;
  carregandoIngredientes = true;
  carregandoSubmissao = false;

  erro = '';
  sucesso = '';

  constructor(
    private receitaService: ReceitaService,
    private authenticationService: AuthenticationService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  get imagemUrlValida(): boolean {
    const valor = this.imagemUrl.trim();

    if (!valor) {
      return false;
    }

    try {
      const url = new URL(valor);

      return url.protocol === 'http:' || url.protocol === 'https:';
    } catch {
      return false;
    }
  }

  ngOnInit(): void {
    if (!this.authenticationService.obterToken()) {
      this.router.navigate(['/login']);
      return;
    }

    this.carregarCategorias();
    this.carregarIngredientes();
  }

  carregarCategorias(): void {
    this.receitaService.listarCategorias().subscribe({
      next: (dados: Categoria[]) => {
        this.categorias = dados;
        this.carregandoCategorias = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.erro = 'Não foi possível carregar as categorias.';
        this.carregandoCategorias = false;
        this.cdr.markForCheck();
      }
    });
  }

  carregarIngredientes(): void {
    this.receitaService.listarIngredientes().subscribe({
      next: (dados: Ingrediente[]) => {
        this.ingredientes = dados;
        this.carregandoIngredientes = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.erro = 'Não foi possível carregar os ingredientes.';
        this.carregandoIngredientes = false;
        this.cdr.markForCheck();
      }
    });
  }

  adicionarIngrediente(): void {
    if (this.carregandoIngredientes || this.ingredientes.length === 0) {
      return;
    }

    this.ingredientesSelecionados.push({
      ingredienteId: null,
      quantidade: null,
      unidade: ''
    });
  }

  removerIngrediente(index: number): void {
    if (this.ingredientesSelecionados.length > 1) {
      this.ingredientesSelecionados.splice(index, 1);
    } else {
      this.ingredientesSelecionados[0] = {
        ingredienteId: null,
        quantidade: null,
        unidade: ''
      };
    }
  }

  atualizarUnidade(index: number): void {
    const item = this.ingredientesSelecionados[index];

    const ingrediente = this.ingredientes.find(
      i => i.id === item.ingredienteId
    );

    item.unidade = ingrediente?.unidadeMedida ?? '';
  }

  submeterReceita(form: NgForm): void {
    this.erro = '';
    this.sucesso = '';

    if (this.carregandoSubmissao) {
      return;
    }

    if (this.carregandoCategorias || this.carregandoIngredientes) {
      this.erro = 'Aguarda que os dados do formulário terminem de carregar.';
      return;
    }

    if (this.categorias.length === 0 || this.ingredientes.length === 0) {
      this.erro = 'Não existem categorias ou ingredientes disponíveis.';
      return;
    }

    this.nome = this.nome.trim();
    this.descricao = this.descricao.trim();
    this.modoPreparacao = this.modoPreparacao.trim();

    if (this.nome.length < 2 || this.nome.length > 150) {
      this.erro = 'O nome da receita deve ter entre 2 e 150 caracteres.';
      return;
    }

    if (!this.descricao || this.descricao.length > 1000) {
      this.erro = 'A descrição é obrigatória e não pode ultrapassar 1000 caracteres.';
      return;
    }

    if (!this.modoPreparacao || this.modoPreparacao.length > 5000) {
      this.erro = 'O modo de preparação é obrigatório e não pode ultrapassar 5000 caracteres.';
      return;
    }

    if (!['Fácil', 'Média', 'Difícil'].includes(this.dificuldade)) {
      this.erro = 'Seleciona uma dificuldade válida.';
      return;
    }

    if (
      this.duracaoMinutos === null ||
      !Number.isInteger(this.duracaoMinutos) ||
      this.duracaoMinutos <= 0
    ) {
      this.erro = 'A duração deve ser um número inteiro superior a zero.';
      return;
    }

    if (
      this.categoriaId === null ||
      !this.categorias.some(categoria => categoria.id === this.categoriaId)
    ) {
      this.erro = 'Seleciona uma categoria válida.';
      return;
    }

    if (this.imagemUrl.trim() && !this.imagemUrlValida) {
      this.erro = 'Introduz um endereço válido para a fotografia.';
      return;
    }

    if (this.ingredientesSelecionados.length === 0) {
      this.erro = 'Adiciona pelo menos um ingrediente.';
      return;
    }

    const ingredientesValidos = this.ingredientesSelecionados.every(item =>
      item.ingredienteId !== null &&
      this.ingredientes.some(ingrediente => ingrediente.id === item.ingredienteId) &&
      item.quantidade !== null &&
      Number.isFinite(item.quantidade) &&
      item.quantidade > 0 &&
      !!item.unidade.trim()
    );

    if (!ingredientesValidos) {
      this.erro = 'Verifica os ingredientes, quantidades e unidades.';
      return;
    }

    const idsIngredientes = this.ingredientesSelecionados.map(
      item => item.ingredienteId
    );

    if (new Set(idsIngredientes).size !== idsIngredientes.length) {
      this.erro = 'Não podes adicionar o mesmo ingrediente mais do que uma vez.';
      return;
    }

    const dados: NovaReceita = {
      nome: this.nome,
      descricao: this.descricao,
      modoPreparacao: this.modoPreparacao,
      dificuldade: this.dificuldade,
      duracaoMinutos: this.duracaoMinutos,
      categoriaId: this.categoriaId,
      imagemUrl: this.imagemUrl.trim() || null,
      ingredientes: this.ingredientesSelecionados.map(item => ({
        ingredienteId: item.ingredienteId as number,
        quantidade: item.quantidade as number,
        unidade: item.unidade.trim()
      }))
    };

    this.carregandoSubmissao = true;

    this.receitaService.criarReceita(dados).subscribe({
      next: (resposta) => {
        this.sucesso = resposta.mensagem ||
          'Receita submetida para aprovação com sucesso!';

        this.limparFormulario(form);
        this.carregandoSubmissao = false;
        this.cdr.markForCheck();
      },
      error: (erro: HttpErrorResponse) => {

        if (erro.status === 401) {
          this.authenticationService.logout();
          this.router.navigate(['/login']);
          return;
        }

        this.erro = erro.error?.mensagem ||
          'Não foi possível submeter a receita.';

        this.carregandoSubmissao = false;
        this.cdr.markForCheck();
      }
    });
  }

  private limparFormulario(form: NgForm): void {
    this.nome = '';
    this.descricao = '';
    this.modoPreparacao = '';
    this.dificuldade = '';
    this.duracaoMinutos = null;
    this.categoriaId = null;
    this.imagemUrl = '';

    this.ingredientesSelecionados = [{
      ingredienteId: null,
      quantidade: null,
      unidade: ''
    }];

    form.resetForm({
      nome: '',
      descricao: '',
      modoPreparacao: '',
      dificuldade: '',
      duracao: null,
      categoria: null,
      imagemUrl: ''
    });
  }
}
