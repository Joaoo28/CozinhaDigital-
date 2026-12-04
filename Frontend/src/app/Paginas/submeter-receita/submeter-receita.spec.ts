
import { TestBed } from '@angular/core/testing';
import { SubmeterReceita } from './submeter-receita';
import { ReceitaService } from '../../services/receita.service';
import { AuthenticationService } from '../../services/authentication.service';
import { Router, provideRouter } from '@angular/router';
import { ChangeDetectorRef } from '@angular/core';
import { of, throwError } from 'rxjs';
import { vi, describe, it, expect, beforeEach } from 'vitest';

describe('SubmeterReceita', () => {
  let receitaService: {
    listarCategorias: ReturnType<typeof vi.fn>;
    listarIngredientes: ReturnType<typeof vi.fn>;
    criarReceita: ReturnType<typeof vi.fn>;
  };

  let authenticationService: {
    obterToken: ReturnType<typeof vi.fn>;
    logout: ReturnType<typeof vi.fn>;
  };

  let router: Router;

  beforeEach(async () => {
    receitaService = {
      listarCategorias: vi.fn().mockReturnValue(of([
        { id: 1, nome: 'Sobremesas' }
      ])),
      listarIngredientes: vi.fn().mockReturnValue(of([
        { id: 1, nome: 'Farinha', unidadeMedida: 'g' },
        { id: 2, nome: 'Açúcar', unidadeMedida: 'g' }
      ])),
      criarReceita: vi.fn()
    };

    authenticationService = {
      obterToken: vi.fn().mockReturnValue('token-teste'),
      logout: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SubmeterReceita],
      providers: [
        {
          provide: ReceitaService,
          useValue: receitaService
        },
        {
          provide: AuthenticationService,
          useValue: authenticationService
        },
        provideRouter([]),
        {
          provide: ChangeDetectorRef,
          useValue: {
            markForCheck: vi.fn()
          }
        }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  function criarComponente() {
    const fixture = TestBed.createComponent(SubmeterReceita);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  function preencherReceita(component: SubmeterReceita) {
    component.nome = 'Bolo de chocolate';
    component.descricao = 'Um bolo simples de chocolate.';
    component.modoPreparacao = 'Misturar os ingredientes e levar ao forno.';
    component.dificuldade = 'Fácil';
    component.duracaoMinutos = 40;
    component.categoriaId = 1;
    component.ingredientesSelecionados = [
      {
        ingredienteId: 1,
        quantidade: 200,
        unidade: 'g'
      }
    ];
  }

  it('Deve criar o componente', () => {
    const component = criarComponente();

    expect(component).toBeTruthy();
  });

  it('Deve redirecionar para o login quando não existe token', () => {
    authenticationService.obterToken.mockReturnValue(null);

    criarComponente();

    expect(router.navigate).toHaveBeenCalledWith(['/login']);
    expect(receitaService.listarCategorias).not.toHaveBeenCalled();
    expect(receitaService.listarIngredientes).not.toHaveBeenCalled();
  });

  it('Deve carregar categorias e ingredientes', () => {
    const component = criarComponente();

    expect(component.categorias.length).toBe(1);
    expect(component.ingredientes.length).toBe(2);
    expect(component.carregandoCategorias).toBe(false);
    expect(component.carregandoIngredientes).toBe(false);
  });

  it('Deve rejeitar nome demasiado curto', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.nome = 'A';

    component.submeterReceita();

    expect(component.erro).toBe(
      'O nome da receita deve ter entre 2 e 150 caracteres.'
    );
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve rejeitar descrição vazia', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.descricao = '';

    component.submeterReceita();

    expect(component.erro).toBe(
      'A descrição é obrigatória e não pode ultrapassar 1000 caracteres.'
    );
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve rejeitar dificuldade inválida', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.dificuldade = 'Muito difícil';

    component.submeterReceita();

    expect(component.erro).toBe('Seleciona uma dificuldade válida.');
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve rejeitar duração igual ou inferior a zero', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.duracaoMinutos = 0;

    component.submeterReceita();

    expect(component.erro).toBe(
      'A duração deve ser um número inteiro superior a zero.'
    );
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve rejeitar categoria inválida', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.categoriaId = 99;

    component.submeterReceita();

    expect(component.erro).toBe('Seleciona uma categoria válida.');
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve rejeitar ingredientes incompletos', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.ingredientesSelecionados[0].quantidade = null;

    component.submeterReceita();

    expect(component.erro).toBe(
      'Verifica os ingredientes, quantidades e unidades.'
    );
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve rejeitar ingredientes repetidos', () => {
    const component = criarComponente();

    preencherReceita(component);
    component.ingredientesSelecionados = [
      { ingredienteId: 1, quantidade: 100, unidade: 'g' },
      { ingredienteId: 1, quantidade: 200, unidade: 'g' }
    ];

    component.submeterReceita();

    expect(component.erro).toBe(
      'Não podes adicionar o mesmo ingrediente mais do que uma vez.'
    );
    expect(receitaService.criarReceita).not.toHaveBeenCalled();
  });

  it('Deve submeter uma receita válida com sucesso', () => {
    const component = criarComponente();

    receitaService.criarReceita.mockReturnValue(
      of({ mensagem: 'Receita submetida com sucesso!' })
    );

    preencherReceita(component);
    component.submeterReceita();

    expect(receitaService.criarReceita).toHaveBeenCalledWith({
      nome: 'Bolo de chocolate',
      descricao: 'Um bolo simples de chocolate.',
      modoPreparacao: 'Misturar os ingredientes e levar ao forno.',
      dificuldade: 'Fácil',
      duracaoMinutos: 40,
      categoriaId: 1,
      imagemUrl: null,
      ingredientes: [
        {
          ingredienteId: 1,
          quantidade: 200,
          unidade: 'g'
        }
      ]
    });

    expect(component.sucesso).toBe('Receita submetida com sucesso!');
    expect(component.nome).toBe('');
    expect(component.carregandoSubmissao).toBe(false);
  });

  it('Deve apresentar erro quando a API rejeita a receita', () => {
    const component = criarComponente();

    receitaService.criarReceita.mockReturnValue(
      throwError(() => ({
        status: 400,
        error: {
          mensagem: 'Dados inválidos.'
        }
      }))
    );

    preencherReceita(component);
    component.submeterReceita();

    expect(component.erro).toBe('Dados inválidos.');
    expect(component.carregandoSubmissao).toBe(false);
  });

  it('Deve terminar sessão e redirecionar quando a API devolve 401', () => {
    const component = criarComponente();

    receitaService.criarReceita.mockReturnValue(
      throwError(() => ({
        status: 401,
        error: {}
      }))
    );

    preencherReceita(component);
    component.submeterReceita();

    expect(authenticationService.logout).toHaveBeenCalled();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
