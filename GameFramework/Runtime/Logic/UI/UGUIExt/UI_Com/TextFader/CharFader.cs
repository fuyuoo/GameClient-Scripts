using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class CharFader : BaseMeshEffect, IMeshModifier {

	static List<UIVertex> s_TmpVertices = new List<UIVertex>();
	static UIVertex[] s_TmpVerticesQuad = new UIVertex[4];

	int charIndex = -1;
	byte alpha = 0;

	public void SetCharAlpha(int charIndex, byte alpha) {
		this.charIndex = charIndex;
		this.alpha = alpha;
		graphic.SetVerticesDirty();
	}

	public override void ModifyMesh(VertexHelper toFill)
	{
		if (!IsActive())
			return;

		if( charIndex == -1 )
			return;

		int vertCount = toFill.currentVertCount;
		//考虑预先分配足够容量减少扩容次数。
		if (s_TmpVertices.Capacity < vertCount)
		{
			s_TmpVertices.Capacity = vertCount;
		}
		
		for( int i = 0; i < vertCount; i++ )
		{
			if( s_TmpVertices.Count < (i+1) )
			{
				s_TmpVertices.Add( new UIVertex() );
			}
			UIVertex vert = s_TmpVertices[i];
			toFill.PopulateUIVertex( ref vert, i );
			s_TmpVertices[i] = vert;
		}

		toFill.Clear();

		for( int i = 0; i < vertCount; i++ )
		{
			int tempVertsIndex = i & 3;
			s_TmpVerticesQuad[tempVertsIndex] = s_TmpVertices[i];


			int letterIndex = i / 4;

			if( charIndex == letterIndex )
			{
				var color = s_TmpVerticesQuad[tempVertsIndex].color;
				color.a = alpha;
				s_TmpVerticesQuad[tempVertsIndex].color = color;
			}


			if( tempVertsIndex == 3 )
			{
				toFill.AddUIVertexQuad( s_TmpVerticesQuad );
			}
		}
	}
}
