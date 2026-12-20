import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

import { MigasComponent } from '../migas/migas.component';
import { AutenticacionService } from '../../../core/services/autenticacion.service';
import { MenuService } from '../../../core/services/menu.service';
import { TooltipDirective } from '../tooltip/tooltip.directive';
import { CambiarPasswordComponent } from '../cambiar-password/cambiar-password.component';
import { MenuConfiguracionComponent } from '../menu-configuracion/menu-configuracion.component';

@Component({
  selector: 'app-menu-principal',
  imports: [
    RouterLink,
    RouterLinkActive,
    MigasComponent,
    TooltipDirective,
    CambiarPasswordComponent,
    MenuConfiguracionComponent
  ],
  templateUrl: './menu-principal.component.html'
})
export class MenuPrincipalComponent {
  protected readonly autenticacion = inject(AutenticacionService);
  private readonly menu = inject(MenuService);
  private readonly router = inject(Router);

  protected readonly contraido = this.menu.contraido;
  protected readonly cambiandoPassword = signal(false);
  protected readonly usuario = this.autenticacion.obtenerUsuario();
  protected readonly empresa = this.usuario?.empresaRazonSocial
    || (this.autenticacion.tienePermiso('plataforma.empresas.ver') ? 'Plataforma' : '');

  protected alternar(): void {
    this.menu.alternar();
  }

  protected cerrarSesion(): void {
    this.autenticacion.salir().subscribe(() => void this.router.navigateByUrl('/login'));
  }

  protected administracionPlataforma(): boolean {
    return this.autenticacion.tienePermiso('plataforma.empresas.ver')
      || this.puedeUsarUsuarios()
      || this.puedeUsarRoles()
      || this.puedeUsarGrupos();
  }

  protected puedeUsarUsuarios(): boolean {
    return this.autenticacion.tienePermiso('plataforma.usuarios.ver');
  }

  protected puedeUsarRoles(): boolean {
    return this.autenticacion.tienePermiso('plataforma.roles.ver');
  }

  protected puedeUsarGrupos(): boolean {
    return this.autenticacion.tienePermiso('plataforma.grupos.ver');
  }

  protected operacion(): boolean {
    return this.autenticacion.tienePermiso('propuestas.ver')
      || this.autenticacion.tienePermiso('clientes.ver')
      || this.autenticacion.tienePermiso('facturacion.ver')
      || this.autenticacion.tienePermiso('etiquetas.ver')
      || this.autenticacion.tienePermiso('catalogos.operativos.ver');
  }

  protected irInicio(): void {
    const ruta = this.autenticacion.tienePermiso('plataforma.empresas.ver')
      ? '/administracion/empresas'
      : this.autenticacion.tienePermiso('propuestas.ver')
        ? '/propuestas'
        : this.autenticacion.tienePermiso('clientes.ver')
          ? '/clientes'
          : this.autenticacion.tienePermiso('cargos.crear')
            ? '/administracion/cargos'
            : '/acceso-denegado';

    void this.router.navigateByUrl(ruta);
  }
}
