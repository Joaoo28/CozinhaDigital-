
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthenticationService } from './authentication.service';

export interface Favorito {
  id: number;
  receitaId: number;
  receita: {
    id: number;
    nome: string;
    descricao: string;
    imagemUrl: string | null;
    dificuldade: string;
    duracaoMinutos: number;
    categoria: string | null;
  } | null;
}

export interface FavoritoCriado {
  id: number;
  receitaId: number;
  utilizadorId: number;
  mensagem: string;
}

@Injectable({
  providedIn: 'root'
})
export class FavoritoService {

  private apiUrl = 'https://localhost:7095/api/Favoritos';

  constructor(
    private http: HttpClient,
    private authenticationService: AuthenticationService
  ) {}

  private obterHeaders(): HttpHeaders {
    return new HttpHeaders({
      Authorization: `Bearer ${this.authenticationService.obterToken() ?? ''}`
    });
  }

  listarFavoritos(): Observable<Favorito[]> {
    return this.http.get<Favorito[]>(
      this.apiUrl,
      { headers: this.obterHeaders() }
    );
  }

  adicionarFavorito(receitaId: number): Observable<FavoritoCriado> {
    return this.http.post<FavoritoCriado>(
      `${this.apiUrl}/${receitaId}`,
      null,
      { headers: this.obterHeaders() }
    );
  }

  removerFavorito(receitaId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/${receitaId}`,
      { headers: this.obterHeaders() }
    );
  }
}
