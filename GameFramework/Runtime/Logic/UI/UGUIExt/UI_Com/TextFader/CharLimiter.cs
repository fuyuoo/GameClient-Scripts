using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class CharLimiter : BaseMeshEffect, IMeshModifier {

	[SerializeField]
	int m_NumberOfLetters = -1;

	public int NumberOfLetters {
		get {
			return m_NumberOfLetters;
		}
		set {
			
			if( value == m_NumberOfLetters )
				return;
			
			m_NumberOfLetters = value;
			graphic.SetVerticesDirty();
		}
	}

	static List<UIVertex> s_TmpVertices = new List<UIVertex>();
	static UIVertex[] s_TmpVerticesQuad = new UIVertex[4];

	public override void ModifyMesh(VertexHelper toFill)
	{
		if (!IsActive())
			return;

		if( m_NumberOfLetters == -1 )
			return;

		int vertCount = toFill.currentVertCount;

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

		int numberOfVertices = Mathf.Min(m_NumberOfLetters * 4, vertCount);
		toFill.Clear();

		for( int i = 0; i < numberOfVertices && i < s_TmpVertices.Count; i++ )
		{
			int tempVertsIndex = i & 3;
			s_TmpVerticesQuad[tempVertsIndex] = s_TmpVertices[i];
			if( tempVertsIndex == 3 )
			{
				toFill.AddUIVertexQuad( s_TmpVerticesQuad );
			}
		}
	}
}
