
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthenticationService } from './authentication.service';

export interface IngredienteReceita {
  id: number;
  ingredienteId: number;
  quantidade: number;
  unidade: string;
  ingrediente: {
    id: number;
    nome: string;
    unidadeMedida: string;
  } | null;
}

export interface Receita {
  id: number;
  nome: string;
  descricao: string;
  imagemUrl?: string | null;
  modoPreparacao?: string;
  dificuldade: string;
  duracaoMinutos: number;
  categoriaId: number;
  categoria?: {
    id: number;
    nome: string;
  } | null;
  ingredientes?: IngredienteReceita[];
}

export interface Categoria {
  id: number;
  nome: string;
  descricao: string;
}

export interface Ingrediente {
  id: number;
  nome: string;
  unidadeMedida: string;
}

export interface NovoIngredienteReceita {
  ingredienteId: number;
  quantidade: number;
  unidade: string;
}

export interface NovaReceita {
  nome: string;
  descricao: string;
  modoPreparacao: string;
  dificuldade: string;
  duracaoMinutos: number;
  categoriaId: number;
  imagemUrl?: string | null;
  ingredientes: NovoIngredienteReceita[];
}

export interface ReceitaSubmetida {
  id: number;
  nome: string;
  validada: boolean;
  mensagem: string;
}

export interface Comentario {
  id: number;
  texto: string;
  dataCriacao: string;
  receitaId: number;
  utilizador: {
    id: number;
    nome: string;
  } | null;
}

export interface Avaliacao {
  id: number;
  classificacao: number;
  receitaId: number;
  utilizador: {
    id: number;
    nome: string;
  } | null;
}

@Injectable({
  providedIn: 'root'
})
export class ReceitaService {

  private baseUrl = 'https://localhost:7095/api';

  private apiUrl = `${this.baseUrl}/Receitas`;
  private categoriasUrl = `${this.baseUrl}/Categorias`;
  private ingredientesUrl = `${this.baseUrl}/Ingredientes`;

  constructor(
    private http: HttpClient,
    private authenticationService: AuthenticationService
  ) {}

  private obterHeaders(): HttpHeaders {
    return new HttpHeaders({
      Authorization: `Bearer ${this.authenticationService.obterToken() ?? ''}`
    });
  }

  listarReceitas(): Observable<Receita[]> {
    return this.http.get<Receita[]>(this.apiUrl);
  }

  obterReceita(id: number): Observable<Receita> {
    return this.http.get<Receita>(`${this.apiUrl}/${id}`);
  }

  pesquisarReceitas(nome: string): Observable<Receita[]> {
    return this.http.get<Receita[]>(
      `${this.apiUrl}/pesquisar`,
      { params: { nome } }
    );
  }

  listarCategorias(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(this.categoriasUrl);
  }

  listarIngredientes(): Observable<Ingrediente[]> {
    return this.http.get<Ingrediente[]>(this.ingredientesUrl);
  }

  criarReceita(dados: NovaReceita): Observable<ReceitaSubmetida> {
    return this.http.post<ReceitaSubmetida>(
      this.apiUrl,
      dados,
      { headers: this.obterHeaders() }
    );
  }

  listarReceitasPendentes(): Observable<Receita[]> {
    return this.http.get<Receita[]>(
      `${this.apiUrl}/pendentes`,
      { headers: this.obterHeaders() }
    );
  }

  validarReceita(id: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}/validar`,
      null,
      { headers: this.obterHeaders() }
    );
  }

  rejeitarReceita(id: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}/rejeitar`,
      null,
      { headers: this.obterHeaders() }
    );
  }

  eliminarReceita(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${id}`,
      { headers: this.obterHeaders() }
    );
  }

  listarComentarios(receitaId: number): Observable<Comentario[]> {
    return this.http.get<Comentario[]>(
      `${this.baseUrl}/receitas/${receitaId}/comentarios`
    );
  }

  criarComentario(receitaId: number, texto: string): Observable<Comentario> {
    return this.http.post<Comentario>(
      `${this.baseUrl}/receitas/${receitaId}/comentarios`,
      { texto },
      { headers: this.obterHeaders() }
    );
  }
  eliminarComentario(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/comentarios/${id}`,
      { headers: this.obterHeaders() }
    );
  }

  listarAvaliacoes(receitaId: number): Observable<Avaliacao[]> {
    return this.http.get<Avaliacao[]>(
      `${this.baseUrl}/receitas/${receitaId}/avaliacoes`
    );
  }

  criarAvaliacao(receitaId: number, classificacao: number): Observable<Avaliacao> {
    return this.http.post<Avaliacao>(
      `${this.baseUrl}/receitas/${receitaId}/avaliacoes`,
      { classificacao },
      { headers: this.obterHeaders() }
    );
  }
}
