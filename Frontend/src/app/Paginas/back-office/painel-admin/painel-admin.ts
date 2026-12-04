
import { Component, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthenticationService } from '../../../services/authentication.service';

@Component({
  selector: 'app-painel-admin',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './painel-admin.html',
  styleUrl: './painel-admin.scss'
})
export class PainelAdmin implements OnInit {

  constructor(
    private authenticationService: AuthenticationService,
    private router: Router
  ) {}

  ngOnInit(): void {
    if (!this.authenticationService.obterToken()) {
      this.router.navigate(['/login']);
      return;
    }

    const utilizador = this.authenticationService.obterUtilizador();

    if (utilizador?.tipo !== 'Administrador') {
      this.router.navigate(['/']);
    }
  }
}
