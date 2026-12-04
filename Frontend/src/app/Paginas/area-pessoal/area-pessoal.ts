
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { AuthenticationService, Perfil } from '../../services/authentication.service';

@Component({
  selector: 'app-area-pessoal',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './area-pessoal.html',
  styleUrl: './area-pessoal.scss'
})
export class AreaPessoal implements OnInit {

  perfil: Perfil | null = null;
  carregando = true;
  erro = '';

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

    this.authenticationService.obterPerfil().subscribe({
      next: (dados: Perfil) => {
        this.perfil = dados;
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

        this.erro = 'Não foi possível carregar a Área Pessoal.';
        this.cdr.markForCheck();
      }
    });
  }

  terminarSessao(): void {
    this.authenticationService.logout();
    this.router.navigate(['/']);
  }
}
