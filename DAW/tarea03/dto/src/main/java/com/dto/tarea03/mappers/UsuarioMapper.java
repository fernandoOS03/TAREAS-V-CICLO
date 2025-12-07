package com.dto.tarea03.mappers;

import org.springframework.stereotype.Component;

import com.dto.tarea03.dto.UsuarioRequest;
import com.dto.tarea03.dto.UsuarioResponse;
import com.dto.tarea03.models.Usuario;

@Component
public class UsuarioMapper {
	
	public UsuarioResponse toResponse(Usuario usuario) {
		if(usuario == null) return null;
		
		return new UsuarioResponse(
				usuario.getId(),
				usuario.getName(),
				usuario.getLastName(), 
				usuario.getAge()
				);
	}
	
	public Usuario toEntity (UsuarioRequest request) {
			Usuario usuario = new Usuario();
			
			usuario.setName(request.name());
			usuario.setLastName(request.lastName());
			usuario.setAge(request.age());
			usuario.setPassword(request.password());
			
			return usuario;
		}

}
