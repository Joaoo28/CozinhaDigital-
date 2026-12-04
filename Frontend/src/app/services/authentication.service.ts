
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface UtilizadorAutenticado {
  id: number;
  nome: string;
  email: string;
  tipo: string;
}

export interface LoginResposta {
  accessToken: string;
  expiresAtUtc: string;
  utilizador: UtilizadorAutenticado;
}

export interface UtilizadorAdmin {
  id: number;
  nome: string;
  email: string;
  tipo: string;
  bloqueado: boolean;
}

export interface Perfil {
  id: number;
  nome: string;
  email: string;
  tipo: string;
}

export interface PerfilAtualizado {
  nome: string;
  email: string;
}

export interface MensagemResposta {
  mensagem: string;
}

interface RespostaRegisto {
  id: number;
  nome: string;
  email: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {

  private apiUrl = 'https://localhost:7095/api/Utilizadores';
  private tokenKey = 'token';
  private utilizadorKey = 'utilizador';

  constructor(private http: HttpClient) {}

  private obterHeaders() {
    return {
      Authorization: `Bearer ${this.obterToken() ?? ''}`
    };
  }

  login(email: string, password: string): Observable<LoginResposta> {
    return this.http.post<LoginResposta>(
      `${this.apiUrl}/login`,
      { email, password }
    ).pipe(
      tap(resposta => {
        localStorage.setItem(this.tokenKey, resposta.accessToken);
        localStorage.setItem(
          this.utilizadorKey,
          JSON.stringify(resposta.utilizador)
        );
      })
    );
  }

  registar(
    nome: string,
    email: string,
    password: string
  ): Observable<RespostaRegisto> {
    return this.http.post<RespostaRegisto>(
      `${this.apiUrl}/registar`,
      { nome, email, password }
    );
  }

  obterToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  obterUtilizador(): UtilizadorAutenticado | null {
    const dados = localStorage.getItem(this.utilizadorKey);

    if (!dados) {
      return null;
    }

    try {
      return JSON.parse(dados) as UtilizadorAutenticado;
    } catch {
      return null;
    }
  }

  obterPerfil(): Observable<Perfil> {
    return this.http.get<Perfil>(
      `${this.apiUrl}/perfil`,
      { headers: this.obterHeaders() }
    );
  }

  atualizarPerfil(
    nome: string,
    email: string
  ): Observable<PerfilAtualizado> {
    return this.http.put<PerfilAtualizado>(
      `${this.apiUrl}/perfil`,
      { nome, email },
      { headers: this.obterHeaders() }
    ).pipe(
      tap(resposta => {
        const utilizadorAtual = this.obterUtilizador();

        if (utilizadorAtual) {
          localStorage.setItem(
            this.utilizadorKey,
            JSON.stringify({
              ...utilizadorAtual,
              nome: resposta.nome,
              email: resposta.email
            })
          );
        }
      })
    );
  }

  alterarPassword(
    passwordAtual: string,
    novaPassword: string
  ): Observable<MensagemResposta> {
    return this.http.put<MensagemResposta>(
      `${this.apiUrl}/perfil/password`,
      {
        passwordAtual,
        novaPassword
      },
      { headers: this.obterHeaders() }
    );
  }

  listarUtilizadores(): Observable<UtilizadorAdmin[]> {
    return this.http.get<UtilizadorAdmin[]>(
      this.apiUrl,
      { headers: this.obterHeaders() }
    );
  }

  bloquearUtilizador(id: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}/bloquear`,
      {},
      { headers: this.obterHeaders() }
    );
  }

  desbloquearUtilizador(id: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${id}/desbloquear`,
      {},
      { headers: this.obterHeaders() }
    );
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.utilizadorKey);
  }
}
