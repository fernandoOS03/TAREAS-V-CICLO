package com.dto.tarea03.service;

import org.springframework.stereotype.Service;

import com.dto.tarea03.dto.UsuarioRequest;
import com.dto.tarea03.dto.UsuarioResponse;
import com.dto.tarea03.mappers.UsuarioMapper;
import com.dto.tarea03.models.Usuario;
import com.dto.tarea03.repository.UsuarioRepository;

import lombok.RequiredArgsConstructor;

@Service
@RequiredArgsConstructor
public class UsuarioService {
	
	private final UsuarioRepository usuarioRepository;
	private final UsuarioMapper usuarioMapper;
	
	public UsuarioResponse obtenerPorID(Integer id) {
		Usuario entidad = usuarioRepository.findById(id)
				.orElseThrow(() -> new RuntimeException("Usuario no encontrado."));
		
		return usuarioMapper.toResponse(entidad);
		
	}
	
	public UsuarioResponse crearUsuario(UsuarioRequest request) {
		//Primer se convierte el dto a entidad
		Usuario nuevaEntidad = usuarioMapper.toEntity(request);
		
		//guardarmos en base de datos
		Usuario usuarioGuardado = usuarioRepository.save(nuevaEntidad);
		
		return usuarioMapper.toResponse(usuarioGuardado);
		
	}
	
}
